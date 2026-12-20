# CS2 Server Desk

**English** | [עברית](README.he.md)

A Windows tool for running and managing a private Counter-Strike 2 server, with a bilingual interface in English and Hebrew. The interface opens in your local browser and adapts to the window width. You can zoom in or out with `Ctrl +` and `Ctrl -`, and switch the language from the top bar.

## Getting Started on Windows

1. Extract the ZIP package from the releases page and run `CS2 Server Desk Web 1.3.0.exe`. If you closed the browser tab, reopen it from the tool's icon in the Windows notification area. [Download the latest release](../../releases/latest)
2. In **Server setup**, choose a map, game mode, number of slots and bot settings. **Start server** begins the session.
3. In **Session**, copy the connection command. In CS2, enable the developer console under **Settings → Game → Enable Developer Console**, open it and paste the command.

On first launch, the tool searches your Steam libraries for CS2. You can select or change the installation folder in Server setup. If a server from a previous version is already running, stop it before starting the new server on the same port, or choose a different port.

## Session Management

- **Map and game mode** can be changed while the server is running. **Apply rules and bots** applies the settings and replaces the bots so that the new count and difficulty take effect.
- **Bots:** choose a count for each team with the slider, or enter an exact value next to it. Under **Bot weapons**, choose **Knives only**, **Pistols only** or **All weapons**. If the server is running, click **Apply rules and bots**. The weapon mode accepted by the server is shown in **Session**.
- **Server slots:** you can request up to 64. The **1 vs 60** preset sets 64 slots, 60 bots on the opposing team and turns off auto-balance. If a server with a different capacity is already running, click **Restart server and apply** and reconnect to the team you chose. If the capacity already matches, click **Apply rules and bots**. When the supply of bots at the selected difficulty runs out, the tool can fill from adjacent difficulty levels. The session page shows the requested count, the count accepted by the game and the number of bots currently alive.
- **Player health:** select a live player or bot in the **Players** tab and apply a value between 1 and 1000 HP. The add-on verifies the participant's identity and reapplies the value when they respawn within the same connection. Enter 100 to restore normal health.
- **Team limits:** set separate capacities for T and CT with the add-on. A value of 0 keeps the game's own rules. Changing a limit blocks new joins beyond it, while participants already on the team can stay. The base game also lets you set an allowed team-size difference and auto-balance.
- **X-ray:** you can copy the built-in spectator command. With the add-on, you can also toggle training outlines, which apply to all participants in the private session. The app manages a separate server process, and your regular game client runs as usual during official matches.
- **Ammunition:** choose normal mode, infinite reserve with reloading, or continuous fire without reloading. There are also controls for friendly fire, money, round time, freeze time, ending the warmup and restarting the match.
- **Grenades:** enable **Unlimited purchased grenades**, apply the rules and buy the grenade type you want. The add-on restores the grenade after each throw until death or a map change. In **No reload** mode, CS2 keeps the grenade in the inventory.

## Playing with Friends over Radmin VPN

1. Create a private network in Radmin VPN and connect the host and friends to it. All participants need a matching game version.
2. Select **Radmin VPN** in Server setup, click **Detect** or paste the IPv4 address shown for the host in Radmin. Enter a join password and start the server.
3. To share connection details, copy the command with the password from **Quick connect**. The same command works for the host. If Windows Firewall blocks the connection, allow UDP traffic on the game port for the server's `cs2.exe` on the Radmin adapter.
4. If the connection is rejected because of anonymous hosting or a LAN restriction, create a server token for App ID 730 in the host's Steam account and enter it in the token field before starting. After closing the app, re-enter the join password and the token. [Steam server tokens](https://steamcommunity.com/dev/managegameservers) · [Radmin VPN help](https://www.radmin-vpn.com/help/index.html) · [Steam LAN restriction](https://help.steampowered.com/en/faqs/view/58CB-73CB-1709-6182)

## Installing the Server Add-on

The tool works with a standard installation for launching the server, maps, bots and game rules. Your settings profile is saved in your Windows account.

To enable grenade refills, individual HP, persistent team limits and training outlines, prepare a dedicated server instance with `Prepare-AddonServer.ps1`. The script creates a new folder on the same drive, links the large game assets and copies the executables and configuration files. It installs the add-on in the new folder. After every major CS2 update, prepare a new instance from the current game version and select it in the app.

Download the Windows package of Metamod and the CounterStrikeSharp for Windows package **with Runtime**, in versions that match your local CS2. The versions used here are Metamod build 1493 and CounterStrikeSharp 1.0.381. [Metamod build 1493](https://mms.alliedmods.net/mmsdrop/2.0/mmsource-2.0.0-git1493-windows.zip) · [CounterStrikeSharp 1.0.381](https://github.com/roflmuffin/CounterStrikeSharp/releases/tag/v1.0.381) · [Installing CounterStrikeSharp](https://docs.cssharp.dev/docs/guides/getting-started.html)

Run the following in PowerShell from the extracted folder and enter the paths when prompted:

```powershell
.\Prepare-AddonServer.ps1 `
  -SteamInstall (Read-Host 'CS2 installation folder') `
  -DedicatedRoot (Read-Host 'New dedicated server folder on the same drive') `
  -MetamodZip (Read-Host 'Metamod ZIP path') `
  -CounterStrikeSharpZip (Read-Host 'CounterStrikeSharp ZIP path')
```

Then select the folder created by the script in **Server setup**.

## Building from Source

On Windows x64, you can build the desktop app with `Build.ps1` and the .NET Framework included with Windows.

```powershell
dotnet build .\addon\ServerDesk.csproj -c Release -o .\dist\addon
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Build.ps1
```

Building the add-on requires the .NET 10 SDK. The server is launched with `cs2.exe -dedicated`. Server management runs over RCON, protected by a random password generated for each session. [Valve dedicated server documentation](https://developer.valvesoftware.com/wiki/Counter-Strike_2/Dedicated_Servers)
