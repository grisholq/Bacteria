param(
  [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe",
  [string]$ProjectPath = (Get-Location).Path
)
$log = Join-Path $ProjectPath "build_windows.log"
if (!(Test-Path $UnityPath)) { Write-Error "Unity not found: $UnityPath"; exit 1 }
Write-Host "Building Windows with $UnityPath"
$arguments = "-batchmode -quit -nographics -projectPath `"$ProjectPath`" -executeMethod BuildScript.BuildWindows64 -logFile `"$log`""
$process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -Wait -PassThru
$code = $process.ExitCode
Write-Host "Exit code: $code"
Write-Host "Log: $log"
exit $code
