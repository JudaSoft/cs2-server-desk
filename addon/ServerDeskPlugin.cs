using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Cvars;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;

[assembly: AssemblyVersion("1.1.1.0")]

namespace Cs2Admin.Addon;

public sealed class ServerDeskPlugin : BasePlugin
{
    public override string ModuleName => "CS2 Server Desk";
    public override string ModuleVersion => GetType().Assembly.GetName().Version!.ToString(3);

    private readonly Dictionary<int, PlayerSettings> players = new();
    private readonly Dictionary<int, int> pendingTeams = new();
    private readonly Dictionary<int, OutlineModels> outlines = new();
    private int capT, capCt;
    private bool showOutlines, roundStaging, refillGrenades;
    private ConVar<int>? infiniteAmmo;
    private DateTime mapReadyAt;

    public override void Load(bool hotReload)
    {
        infiniteAmmo = ConVar<int>.Find("sv_infinite_ammo");
        AddCommand("css_desk_players", "List the connected players for Server Desk.", ListPlayers);
        AddCommand("css_desk_hp", "Set the selected player's HP.", SetHealth);
        AddCommand("css_desk_caps", "Set the T and CT membership limits.", SetCaps);
        AddCommand("css_desk_outline", "Set private training outlines for all participants.", SetOutlines);
        AddCommand("css_desk_grenades", "Refill purchased grenades for human players.", SetGrenades);
        AddCommandListener("jointeam", OnJoinTeam);
        RegisterEventHandler<EventPlayerTeam>(OnPlayerTeam);
        RegisterEventHandler<EventPlayerSpawn>(OnPlayerSpawn);
        RegisterEventHandler<EventItemPurchase>(OnPurchase);
        RegisterEventHandler<EventGrenadeThrown>(OnGrenadeThrown);
        RegisterEventHandler<EventPlayerDeath>((ev, _) => {
            if (ev.Userid is { IsValid: true } victim) ForPlayer(victim).PurchasedGrenades.Clear();
            return HookResult.Continue;
        });
        RegisterEventHandler<EventRoundPrestart>((_, _) => { roundStaging = true; return HookResult.Continue; });
        RegisterEventHandler<EventRoundFreezeEnd>((_, _) => { roundStaging = false; return HookResult.Continue; });
        RegisterListener<Listeners.OnClientDisconnect>(slot => {
            players.Remove(slot);
            pendingTeams.Remove(slot);
        });
        RegisterListener<Listeners.OnMapStart>(_ => {
            pendingTeams.Clear();
            foreach (var entry in players.Values) entry.PurchasedGrenades.Clear();
            outlines.Clear();
            roundStaging = false;
            mapReadyAt = DateTime.UtcNow.AddSeconds(2);
        });
        RegisterListener<Listeners.OnMapEnd>(ClearOutlines);
        AddTimer(0.5f, SyncOutlines, TimerFlags.REPEAT);
    }

    public override void Unload(bool hotReload) => ClearOutlines();

    private PlayerSettings ForPlayer(CCSPlayerController player)
    {
        if (players.TryGetValue(player.Slot, out var entry) && entry.Handle == player.Handle && entry.UserId == player.UserId)
            return entry;
        entry = new PlayerSettings(Guid.NewGuid().ToString("N"), player.Handle, player.UserId);
        players[player.Slot] = entry;
        return entry;
    }

    private static IEnumerable<CCSPlayerController> Roster() => Utilities.GetPlayers().Where(p => p.IsValid && !p.IsHLTV);

    private void ListPlayers(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller is not null) return;
        command.ReplyToCommand("CS2DESK_ADDON 1");
        command.ReplyToCommand($"CS2DESK_CAPS {capT} {capCt}");
        command.ReplyToCommand($"CS2DESK_OUTLINE {(showOutlines ? 1 : 0)} {outlines.Count}");
        command.ReplyToCommand($"CS2DESK_GRENADES {(refillGrenades ? 1 : 0)}");
        foreach (var player in Roster())
        {
            var entry = ForPlayer(player);
            var pawn = player.PlayerPawn.Value;
            int health = player.PawnIsAlive && pawn is { IsValid: true } ? Math.Max(0, pawn.Health) : 0;
            string team = player.TeamNum switch { 2 => "T", 3 => "CT", 1 => "SPEC", _ => "NONE" };
            string name = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.IsNullOrEmpty(player.PlayerName) ? "?" : player.PlayerName));
            command.ReplyToCommand($"CS2DESK_PLAYER {player.Slot} {entry.Key} {team} {health} {(player.IsBot ? 1 : 0)} {name}");
        }
    }

    private void SetHealth(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller is not null) return;
        if (command.ArgCount == 3 && int.TryParse(command.GetArg(2), out int hp) && hp is >= 1 and <= 1000)
        {
            var player = Roster().FirstOrDefault(p => ForPlayer(p).Key == command.GetArg(1));
            if (player is { PawnIsAlive: true } && WriteHealth(player, hp))
            {
                ForPlayer(player).Health = hp;
                command.ReplyToCommand("CS2DESK_HP OK");
                return;
            }
        }
        command.ReplyToCommand("CS2DESK_HP UNAVAILABLE");
    }

    private HookResult OnPlayerSpawn(EventPlayerSpawn ev, GameEventInfo _)
    {
        var player = ev.Userid;
        if (player is not { IsValid: true } || ForPlayer(player).Health is not int hp) return HookResult.Continue;
        int slot = player.Slot;
        string key = ForPlayer(player).Key;
        Server.NextFrame(() => {
            var current = Utilities.GetPlayerFromSlot(slot);
            if (current is { IsValid: true, PawnIsAlive: true } && ForPlayer(current).Key == key)
                WriteHealth(current, hp);
        });
        return HookResult.Continue;
    }

    private static bool WriteHealth(CCSPlayerController player, int value)
    {
        if (player.PlayerPawn.Value is not { IsValid: true } pawn || pawn.Health <= 0) return false;
        pawn.MaxHealth = value;
        pawn.Health = value;
        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iMaxHealth");
        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        return true;
    }

    private void SetCaps(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller is not null) return;
        if (command.ArgCount == 3 && int.TryParse(command.GetArg(1), out int t) && int.TryParse(command.GetArg(2), out int ct) &&
            t is >= 0 and <= 64 && ct is >= 0 and <= 64)
        {
            capT = t;
            capCt = ct;
            command.ReplyToCommand("CS2DESK_CAPS OK");
        }
    }

    private void SetGrenades(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller is not null || command.ArgCount != 2 || command.GetArg(1) is not ("0" or "1")) return;
        refillGrenades = command.GetArg(1) == "1";
        if (!refillGrenades)
            foreach (var entry in players.Values) entry.PurchasedGrenades.Clear();
        command.ReplyToCommand("CS2DESK_GRENADES OK");
    }

    private static string? GrenadeName(string weapon)
    {
        string type = weapon.StartsWith("weapon_", StringComparison.Ordinal) ? weapon.Substring(7) : weapon;
        return type switch
        {
            "flashbang" or "hegrenade" or "smokegrenade" or "molotov" or "incgrenade" or "decoy" or "tagrenade" => "weapon_" + type,
            _ => null
        };
    }

    private HookResult OnPurchase(EventItemPurchase ev, GameEventInfo _)
    {
        if (refillGrenades && ev.Userid is { IsValid: true, IsBot: false } player && GrenadeName(ev.Weapon) is { } grenade)
            ForPlayer(player).PurchasedGrenades.Add(grenade);
        return HookResult.Continue;
    }

    private HookResult OnGrenadeThrown(EventGrenadeThrown ev, GameEventInfo _)
    {
        if (!NeedsGrenadeRefill() || ev.Userid is not { IsValid: true, IsBot: false } player ||
            GrenadeName(ev.Weapon) is not { } grenade)
            return HookResult.Continue;

        var entry = ForPlayer(player);
        if (!entry.PurchasedGrenades.Contains(grenade) || player.PlayerPawn.Value is not { IsValid: true } pawn ||
            pawn.WeaponServices is not { } weapons) return HookResult.Continue;

        int originalCount = CountGrenades(weapons, FindGrenade(weapons, grenade));
        int slot = player.Slot;
        nint pawnHandle = pawn.Handle;
        Server.NextFrame(() => RestoreGrenade(slot, pawnHandle, entry, grenade, Math.Max(1, originalCount), 10));
        return HookResult.Continue;
    }

    // The engine already retains thrown grenades in no-reload mode.
    private bool NeedsGrenadeRefill() => refillGrenades && infiniteAmmo?.Value != 1;

    private static CBasePlayerWeapon? FindGrenade(CPlayer_WeaponServices weapons, string grenade)
    {
        return weapons.MyWeapons.Select(handle => handle.Value)
            .FirstOrDefault(weapon => weapon is { IsValid: true } && weapon.DesignerName == grenade);
    }

    private static int CountGrenades(CPlayer_WeaponServices weapons, CBasePlayerWeapon? grenade)
    {
        if (grenade is null) return 0;
        if (grenade.VData is not { } data || data.PrimaryAmmoType >= weapons.Ammo.Length) return 1;
        return weapons.Ammo[data.PrimaryAmmoType];
    }

    private void RestoreGrenade(int slot, nint pawnHandle, PlayerSettings entry, string grenade, int countBeforeThrow, int retries)
    {
        if (!NeedsGrenadeRefill() || !entry.PurchasedGrenades.Contains(grenade) ||
            Utilities.GetPlayerFromSlot(slot) is not { IsValid: true, PawnIsAlive: true } player ||
            player.PlayerPawn.Value is not { IsValid: true } pawn || pawn.Handle != pawnHandle ||
            pawn.WeaponServices is not { } weapons || !ReferenceEquals(entry, ForPlayer(player)))
            return;

        var held = FindGrenade(weapons, grenade);
        int count = CountGrenades(weapons, held);
        if (count >= countBeforeThrow) return;

        // The spent weapon may remain attached during its throw animation.
        if (held is not null && count == 0 && retries > 0)
        {
            AddTimer(0.05f, () => RestoreGrenade(slot, pawnHandle, entry, grenade, countBeforeThrow, retries - 1),
                TimerFlags.STOP_ON_MAPCHANGE);
            return;
        }

        var replacement = player.GiveNamedItem<CBasePlayerWeapon>(grenade);
        // The give API can drop a new entity if the inventory has filled before the refill.
        if (replacement is { IsValid: true } && replacement.OwnerEntity.Value is not { IsValid: true })
            replacement.Remove();
    }

    private int Cap(int team) => team == 2 ? capT : team == 3 ? capCt : 0;

    private HookResult OnJoinTeam(CCSPlayerController? player, CommandInfo command)
    {
        if (player is not { IsValid: true } || !int.TryParse(command.GetArg(1), out int team) || player.TeamNum == team)
            return HookResult.Continue;
        int limit = Cap(team);
        if (limit == 0 || Roster().Count(p => p.TeamNum == team) < limit) return HookResult.Continue;
        command.ReplyToCommand("This team is full.");
        return HookResult.Handled;
    }

    private HookResult OnPlayerTeam(EventPlayerTeam ev, GameEventInfo _)
    {
        var player = ev.Userid;
        if (player is not { IsValid: true } || ev.Disconnect || Cap(ev.Team) == 0 || ev.Oldteam == ev.Team)
            return HookResult.Continue;
        int slot = player.Slot;
        string key = ForPlayer(player).Key;
        pendingTeams[slot] = ev.Team;
        Server.NextFrame(() => {
            if (!pendingTeams.Remove(slot, out int team) || Cap(team) == 0) return;
            var current = Utilities.GetPlayerFromSlot(slot);
            if (current is not { IsValid: true } || ForPlayer(current).Key != key || current.TeamNum != team) return;
            if (Roster().Count(p => p.TeamNum == team) > Cap(team))
                current.ChangeTeam(CsTeam.Spectator);
        });
        return HookResult.Continue;
    }

    private void SetOutlines(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller is not null || command.ArgCount != 2 || command.GetArg(1) is not ("0" or "1")) return;
        showOutlines = command.GetArg(1) == "1";
        if (!showOutlines) ClearOutlines();
        command.ReplyToCommand("CS2DESK_OUTLINE OK");
    }

    private void SyncOutlines()
    {
        if (!showOutlines || roundStaging || DateTime.UtcNow < mapReadyAt) return;
        var active = Roster().Where(p => p.PawnIsAlive && p.TeamNum is 2 or 3).ToDictionary(p => p.Slot);
        foreach (int slot in outlines.Keys.ToArray())
        {
            var marker = outlines[slot];
            if (active.TryGetValue(slot, out var current) && current.PlayerPawn.Value is { IsValid: true } pawn &&
                pawn.Handle == marker.PawnHandle && current.TeamNum == marker.Team && marker.Glow.IsValid && marker.Relay.IsValid)
                continue;
            marker.Remove();
            outlines.Remove(slot);
        }
        foreach (var player in active.Values)
        {
            if (!outlines.ContainsKey(player.Slot) && CreateOutline(player) is { } marker)
                outlines.Add(player.Slot, marker);
        }
    }

    private static OutlineModels? CreateOutline(CCSPlayerController player)
    {
        if (player.PlayerPawn.Value is not { IsValid: true } pawn) return null;
        string? model = pawn.CBodyComponent?.SceneNode?.GetSkeletonInstance()?.ModelState.ModelName;
        if (string.IsNullOrEmpty(model)) return null;
        var relay = Utilities.CreateEntityByName<CDynamicProp>("prop_dynamic");
        var glow = Utilities.CreateEntityByName<CDynamicProp>("prop_dynamic");
        if (relay is null || !relay.IsValid || glow is null || !glow.IsValid)
        {
            if (relay is { IsValid: true }) relay.Remove();
            if (glow is { IsValid: true }) glow.Remove();
            return null;
        }
        var pair = new OutlineModels(relay, glow, pawn.Handle, player.TeamNum);
        try
        {
            foreach (var prop in new[] { relay, glow })
            {
                prop.SetModel(model);
                prop.Spawnflags = 256;
            }
            relay.RenderMode = RenderMode_t.kRenderNone;
            relay.DispatchSpawn();
            glow.DispatchSpawn();
            relay.Collision.SolidType = SolidType_t.SOLID_NONE;
            glow.Collision.SolidType = SolidType_t.SOLID_NONE;
            glow.Glow.GlowColorOverride = player.TeamNum == 2 ? System.Drawing.Color.Orange : System.Drawing.Color.DeepSkyBlue;
            glow.Glow.GlowRange = 4096;
            glow.Glow.GlowTeam = -1;
            glow.Glow.GlowType = 3;
            Utilities.SetStateChanged(glow, "CBaseModelEntity", "m_Glow");
            relay.AcceptInput("FollowEntity", pawn, relay, "!activator");
            glow.AcceptInput("FollowEntity", relay, glow, "!activator");
            return pair;
        }
        catch
        {
            pair.Remove();
            throw;
        }
    }

    private void ClearOutlines()
    {
        foreach (var marker in outlines.Values) marker.Remove();
        outlines.Clear();
    }

    private sealed record OutlineModels(CDynamicProp Relay, CDynamicProp Glow, nint PawnHandle, int Team)
    {
        public void Remove()
        {
            if (Glow.IsValid) Glow.Remove();
            if (Relay.IsValid) Relay.Remove();
        }
    }

    private sealed record PlayerSettings(string Key, nint Handle, int? UserId)
    {
        public int? Health { get; set; }
        public HashSet<string> PurchasedGrenades { get; } = new(StringComparer.Ordinal);
    }
}
