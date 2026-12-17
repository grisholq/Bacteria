param(
  [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe",
  [string]$ProjectPath = (Get-Location).Path
)
$log = Join-Path $ProjectPath "build_android.log"
if (!(Test-Path $UnityPath)) { Write-Error "Unity not found: $UnityPath"; exit 1 }
Write-Host "Building with $UnityPath"
& $UnityPath -batchmode -quit -nographics -projectPath $ProjectPath -executeMethod BuildScript.BuildAndroidAab -logFile $log
$code = $LASTEXITCODE
Write-Host "Exit code: $code"
Write-Host "Log: $log"
exit $code
