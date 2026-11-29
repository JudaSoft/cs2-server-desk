[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$SteamInstall,
    [Parameter(Mandatory = $true)][string]$DedicatedRoot,
    [string]$MetamodZip,
    [string]$CounterStrikeSharpZip,
    [string]$ExistingFramework
)

$ErrorActionPreference = 'Stop'
$source = (Resolve-Path -LiteralPath $SteamInstall).ProviderPath.TrimEnd('\')
$destination = [IO.Path]::GetFullPath($DedicatedRoot).TrimEnd('\')
if ($source -eq $destination -or $destination.StartsWith($source + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Choose a new dedicated server directory outside the Steam game installation.'
}
if ((Split-Path $source -Qualifier) -ne (Split-Path $destination -Qualifier)) {
    throw 'Choose a dedicated server directory on the same drive as Steam so large game assets can be linked.'
}
if (Test-Path -LiteralPath $destination) {
    throw 'Choose a new directory name. This installer only creates a separate instance.'
}
if (!(Test-Path -LiteralPath (Join-Path $source 'game\bin\win64\cs2.exe') -PathType Leaf)) {
    throw 'The Steam install does not contain game\bin\win64\cs2.exe.'
}
if ($ExistingFramework) {
    $framework = (Resolve-Path -LiteralPath (Join-Path $ExistingFramework 'game\csgo\addons')).ProviderPath
    if (!(Test-Path -LiteralPath (Join-Path $framework 'counterstrikesharp\api\CounterStrikeSharp.API.dll'))) {
        throw 'The existing server does not contain the CounterStrikeSharp API.'
    }
}
else {
    if (!$MetamodZip -or !$CounterStrikeSharpZip) { throw 'Supply the Metamod and CounterStrikeSharp archives.' }
    $metamod = (Resolve-Path -LiteralPath $MetamodZip).ProviderPath
    $sharp = (Resolve-Path -LiteralPath $CounterStrikeSharpZip).ProviderPath
}
$plugin = Join-Path $PSScriptRoot 'dist\addon\ServerDesk.dll'
if (!(Test-Path -LiteralPath $plugin -PathType Leaf)) { $plugin = Join-Path $PSScriptRoot 'addon\ServerDesk.dll' }
$plugin = (Resolve-Path -LiteralPath $plugin).ProviderPath
$sourceGame = Join-Path $source 'game'
$targetGame = Join-Path $destination 'game'
[void][IO.Directory]::CreateDirectory($targetGame)

# Only immutable VPK assets are shared. Binaries, configs and the add-on use separate files.
$files = Get-ChildItem -LiteralPath $sourceGame -Recurse -File
foreach ($file in $files) {
    $relative = $file.FullName.Substring($sourceGame.Length + 1)
    if ($relative -match '^csgo\\(?:addons|logs|replays|save|rpt)\\' -or
        $file.Name -match '^(?:backup_round|~vss)' -or $file.Extension -eq '.mdmp') { continue }
    $target = Join-Path $targetGame $relative
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
    if ($file.Extension -eq '.vpk') {
        New-Item -ItemType HardLink -Path $target -Value $file.FullName | Out-Null
    }
    else {
        [IO.File]::Copy($file.FullName, $target)
    }
}

$targetMod = Join-Path $targetGame 'csgo'
if ($ExistingFramework) {
    $addons = Join-Path $targetMod 'addons'
    [void][IO.Directory]::CreateDirectory($addons)
    foreach ($item in @('metamod','metamod.vdf','metamod_x64.vdf')) {
        $file = Join-Path $framework $item
        if (Test-Path -LiteralPath $file) { Copy-Item -LiteralPath $file -Destination $addons -Recurse }
    }
    $sharpAddons = Join-Path $addons 'counterstrikesharp'
    [void][IO.Directory]::CreateDirectory($sharpAddons)
    foreach ($item in @('api','bin','dotnet','gamedata')) {
        Copy-Item -LiteralPath (Join-Path $framework "counterstrikesharp\$item") -Destination $sharpAddons -Recurse
    }
    $coreConfig = Join-Path $sharpAddons 'configs'
    [void][IO.Directory]::CreateDirectory($coreConfig)
    Copy-Item -LiteralPath (Join-Path $framework 'counterstrikesharp\configs\core.json') -Destination $coreConfig
}
else {
    Expand-Archive -LiteralPath $metamod -DestinationPath $targetMod -Force
    Expand-Archive -LiteralPath $sharp -DestinationPath $targetMod -Force
}
$gameInfo = Join-Path $targetMod 'gameinfo.gi'
$gameInfoText = [IO.File]::ReadAllText($gameInfo)
if ($gameInfoText -notmatch '(?im)^\s*Game\s+csgo/addons/metamod\s*$') {
    $pattern = [regex]'(?im)^([ \t]*)Game_LowViolence[^\r\n]*'
    if (!$pattern.IsMatch($gameInfoText)) { throw 'The expected SearchPaths entry is missing from gameinfo.gi.' }
    $gameInfoText = $pattern.Replace($gameInfoText, { param($line)
        $line.Value + [Environment]::NewLine + $line.Groups[1].Value + 'Game csgo/addons/metamod'
    }, 1)
    [IO.File]::WriteAllText($gameInfo, $gameInfoText)
}
$pluginPath = Join-Path $targetMod 'addons\counterstrikesharp\plugins\ServerDesk'
[void][IO.Directory]::CreateDirectory($pluginPath)
[IO.File]::Copy($plugin, (Join-Path $pluginPath 'ServerDesk.dll'))
Write-Output $destination
