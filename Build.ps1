[CmdletBinding()]
param([switch]$Diagnostics, [string]$OutputName = 'CS2 Server Desk Web 1.3.0.exe')

$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$build = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Path $build -Force | Out-Null
$references = @('WPF\WindowsBase.dll', 'WPF\PresentationCore.dll', 'WPF\PresentationFramework.dll', 'System.Xaml.dll',
    'System.Windows.Forms.dll', 'System.Drawing.dll', 'System.Web.Extensions.dll') | ForEach-Object { '/reference:' + (Join-Path $framework $_) }
$sources = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' -File |
    Where-Object { !$_.Name.StartsWith('.') } | ForEach-Object FullName)
$executable = Join-Path $build $OutputName
$defines = @()
if ($Diagnostics) { $defines += '/define:DESK_DIAGNOSTICS' }
$resources = @('index.html', 'style.css', 'desk.js') | ForEach-Object {
    '/resource:' + (Join-Path $PSScriptRoot "web\$_") + ",web.$_"
}
$addon = Join-Path $build 'addon\ServerDesk.dll'
if (Test-Path -LiteralPath $addon -PathType Leaf) { $resources += '/resource:' + $addon + ',ServerDesk.Addon' }
& (Join-Path $framework 'csc.exe') /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 "/out:$executable" @defines @references @resources @sources
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
Write-Output $executable
