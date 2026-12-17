[CmdletBinding()]
param(
    [string]$Player = 'Builds\Windows\StarRush_v0.4.6\StarRush.exe',
    [ValidateSet('bench','matchFilm','feet','motion','league','teams','classFilm','feel','combat','showcase','continuous','stress04','first','saveProfile','loadProfile','short','reel','stack0','stack1','stack2')][string[]]$Mode = @('feel','stack0','stack1','stack2'),
    [string]$Run = (Get-Date -Format 'yyyyMMdd-HHmmss-fff'),
    [ValidateSet(720,1080)][int]$Height = 720
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if ($Run -notmatch '^[a-zA-Z0-9_-]+$') {throw 'Invalid run label'}
$width = if ($Height -eq 1080) {1920} else {1280}
$exe = (Resolve-Path -LiteralPath $Player).Path
$failed = @()
# Processes share PlayerPrefs under StarRush.QA, including reads on scene change.
# Serialize entire batches so saveProfile/loadProfile and class changes remain atomic.
$probeLock = [System.Threading.Mutex]::new($false, 'Local\StarRush.PlayerProbe')
$acquired = $false
try {
    try { $acquired = $probeLock.WaitOne([TimeSpan]::FromMinutes(20)) }
    catch [System.Threading.AbandonedMutexException] { $acquired = $true }
    if (!$acquired) { throw 'Another Windows probe is still active' }
    foreach ($task in $Mode) {
        $folder = Join-Path $repo "TestResults\Feel\$Run\$task"
        New-Item -ItemType Directory -Path $folder | Out-Null
        $log = Join-Path $folder 'Player.log'
        $flags = "-batchmode -force-d3d11 -screen-fullscreen 0 -screen-width $width -screen-height $Height -rushProbe $task -logFile ""$log"""
        $process = Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $flags -WindowStyle Hidden -PassThru
        if (!$process.WaitForExit(1200000)) {throw "Timeout. Inspect process $($process.Id) in $folder"}
        $process.WaitForExit()
        $lines = [System.IO.File]::ReadAllLines($log)
        $lines | Where-Object { $_ -match '^FEEL|Exception:|Shader error|^PROBE finished|Mixer parameter missing' } | Select-Object -First 48
        $end = "PROBE finished $task"
        if ($process.ExitCode -ne 0 -or !($lines -match $end) -or ($lines -match 'Exception:|Shader error|FEEL FAIL|Mixer parameter missing')) {
            $failed += $task
        }
        if ($task -in 'feel','saveProfile') {
            foreach ($img in 'Finish','Q','E','QE','Ctrl','JumpPad','Absorb','Stack-0','Stack-1','Stack-2') {
                if ((Get-Item -LiteralPath (Join-Path $folder "$img.png")).Length -lt 50000) {throw "Invalid $img.png"}
            }
        }
        if ($task -in 'showcase','continuous') {
            $frames = (Get-ChildItem -LiteralPath $folder -Filter '*.jpg' -File).Count
            if ($frames -lt 24*30 -or ($task -eq 'continuous' -and $frames -lt 24*90)) {throw "Incomplete $task"}
        }
        if ($task -eq 'motion' -and (($lines -match '^PROBE dt=').Count -ne 24 -or !($lines -match 'landed=True') -or !($lines -match '^PROBE orbit yaw=90'))) {throw 'Inspect terrain probe'}
        if ($task -eq 'classFilm' -and (Get-ChildItem -LiteralPath $folder -Filter '*.jpg' -File).Count -ne 1344) {throw 'Incomplete class reel'}
        if ($task -eq 'combat' -and ($lines -match '^FEEL PASS Round ').Count -ne 5) {throw 'Missing challenge'}
        if ($task -eq 'stress04' -and ($lines -match '^STRESS ').Count -ne 20) {throw 'Missing load test'}
        if ($task -eq 'reel' -and (Get-ChildItem -LiteralPath $folder -Filter '*.jpg' -File).Count -ne 1536) {throw 'Incomplete video'}
        if ($task -like 'stack*' -and ($lines -match '^FEEL PERF ').Count -ne 2) {throw 'Missing benchmark'}
        Write-Output "$folder exit $($process.ExitCode)"
    }
    if ($failed.Count) {throw "Review failed probes $failed"}
} finally {
    if ($acquired) { $probeLock.ReleaseMutex() }
    $probeLock.Dispose()
}
