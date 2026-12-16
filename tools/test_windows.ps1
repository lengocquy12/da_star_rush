[CmdletBinding()]
param(
    [string]$Editor = 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe',
    [string]$Player
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repo 'UnityProject'
$run = Join-Path $repo ('TestResults\Windows\' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
New-Item -ItemType Directory -Path $run | Out-Null
Write-Output "Results $run"

function Invoke-StarRushProcess {
    param([string]$Binary, [string]$Folder, [string]$Options, [string]$Name, [string]$Pass)
    $file = Join-Path $run "$Name.log"
    $process = Start-Process -FilePath $Binary -ArgumentList "$Options -logFile ""$file""" -WorkingDirectory $Folder -PassThru -WindowStyle Hidden
    if (!$process.WaitForExit(1800000)) { throw "Timeout. Inspect process $($process.Id) and $file" }
    $process.WaitForExit()
    $lines = [System.IO.File]::ReadAllLines($file)
    $lines | Where-Object { $_ -match '^STAR_RUSH|Exception:|error CS|Shader error' } | ForEach-Object { Write-Host $_ }
    if ($process.ExitCode -ne 0 -or !($lines -match $Pass) -or ($lines -match 'Exception:|error CS|Shader error|STAR_RUSH_INPUT FAIL')) {
        throw "Validation failed. See $file"
    }
    return $lines
}

if (!$Player) {
    $flags = "-batchmode -nographics -projectPath ""$project"" -buildTarget Win64 -executeMethod"
    $null = Invoke-StarRushProcess $Editor $project "$flags RushSetup.Validate -quit" 'validation' 'STAR_RUSH Validation OK'
    $null = Invoke-StarRushProcess $Editor $project "$flags RushControlCheck.Batch" 'control' 'STAR_RUSH_INPUT PASS'
    $lines = Invoke-StarRushProcess $Editor $project "$flags PolishBuild.Windows -quit" 'build' 'STAR_RUSH Win64 .*errors=0'
    $match = $lines | Select-String '^STAR_RUSH Win64 (.*\.exe) bytes=' | Select-Object -Last 1
    $Player = $match.Matches[0].Groups[1].Value
}

$exe = (Resolve-Path -LiteralPath $Player).Path
$flags = '-batchmode -force-d3d11 -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -starRushSmoke'
$lines = Invoke-StarRushProcess $exe $run $flags 'smoke' 'STAR_RUSH Jump height='
foreach ($msg in 'STAR_RUSH Lobby loaded','STAR_RUSH Player','STAR_RUSH Jump height=') {
    if (!($lines -match $msg)) { throw "Missing $msg" }
}
foreach ($img in 'UnityLobby.png','UnityPark.png') {
    if ((Get-Item -LiteralPath (Join-Path $run $img)).Length -lt 50000) { throw "Invalid capture $img" }
}
Write-Output "PASS $exe"
