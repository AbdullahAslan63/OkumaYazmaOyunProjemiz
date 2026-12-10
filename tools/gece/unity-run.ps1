# Kullanım: powershell -NoProfile -ExecutionPolicy Bypass -File tools\gece\unity-run.ps1 [compile|edit|play|all] [test-filtresi] [-Project <yol>]
# unity-run.sh'in Windows karşılığı. all = compile + edit.
# Unity yolu: UNITY_EDITOR_PATH ortam değişkeni (Unity.exe'nin tam yolu). Yoksa Hub'ın varsayılan konumuna bakar.
# Derleme hataları, başarısız testler ve özet dışında bir şey basmaz. Tam log: docs\gece\logs\unity-*.log
# Çıkış kodu: 0 başarılı, 1 derleme/test hatası, 2 editör açık / Unity bulunamadı.
param(
  [ValidateSet('compile','edit','play','all')][string]$Mode = 'all',
  [string]$Filter = '',
  [string]$Project = ''
)
$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch {}
$Root = if ($Project) { (Resolve-Path $Project).Path } else { (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path }

$Unity = $env:UNITY_EDITOR_PATH
if (-not $Unity) { $Unity = 'C:\Program Files\Unity\Hub\Editor\6000.5.3f1\Editor\Unity.exe' }
if (-not (Test-Path -LiteralPath $Unity -PathType Leaf)) {
  Write-Output "HATA: Unity.exe bulunamadı: $Unity (UNITY_EDITOR_PATH ortam değişkenini Unity.exe'nin tam yoluna ayarla)"; exit 2
}

# Editör bu projeyi açıksa Temp\UnityLockfile kilitlidir.
$Lock = Join-Path $Root 'Temp\UnityLockfile'
if (Test-Path -LiteralPath $Lock) {
  try { $fs = [System.IO.File]::Open($Lock, 'Open', 'ReadWrite', 'None'); $fs.Close() }
  catch { Write-Output 'HATA: Unity editörü bu proje için açık görünüyor; batchmode çalıştırılamaz.'; exit 2 }
}

$LogDir = Join-Path $Root 'docs\gece\logs'
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null

function Invoke-Unity([string]$Log, [string[]]$UArgs) {
  $a = @('-batchmode','-nographics','-projectPath',"`"$Root`"",'-logFile',"`"$Log`"") + $UArgs
  $p = Start-Process -FilePath $Unity -ArgumentList $a -PassThru -WindowStyle Hidden
  if (-not $p.WaitForExit(1500000)) { try { Stop-Process -Id $p.Id -Force } catch {}; return 124 }
  return $p.ExitCode
}

function Get-Errors([string]$Log) {
  if (-not (Test-Path -LiteralPath $Log)) { return @() }
  Select-String -LiteralPath $Log -Pattern 'error CS\d+' | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique | Select-Object -First 30
}

$RC = 0
if ($Mode -in 'compile','all') {
  $log = Join-Path $LogDir 'unity-compile.log'
  $code = Invoke-Unity $log @('-quit')
  $e = @(Get-Errors $log)
  if ($e.Count -gt 0) { Write-Output 'DERLEME HATALARI:'; $e | ForEach-Object { Write-Output $_ }; exit 1 }
  elseif ($code -ne 0) { Write-Output "UNITY ÇIKIŞ KODU $code (derleme hatası yok; log: docs\gece\logs\unity-compile.log, son satırlar:)"; Get-Content $log -Tail 8; exit 1 }
  else { Write-Output 'DERLEME: temiz' }
}

function Invoke-Tests([string]$Plat) {
  $xml = Join-Path $LogDir "testresults-$Plat.xml"
  $log = Join-Path $LogDir "unity-$Plat.log"
  Remove-Item -LiteralPath $xml -ErrorAction SilentlyContinue
  # -quit, -runTests ile birlikte kullanılmaz
  $ua = @('-runTests','-testPlatform',$Plat,'-testResults',"`"$xml`"")
  if ($Filter) { $ua += @('-testFilter',"`"$Filter`"") }
  $code = Invoke-Unity $log $ua
  $e = @(Get-Errors $log)
  if ($e.Count -gt 0) { Write-Host "DERLEME HATALARI ($Plat):"; $e | ForEach-Object { Write-Host $_ }; return $false }
  if (-not (Test-Path -LiteralPath $xml)) { Write-Host "${Plat}: sonuç XML yok (çıkış $code). Log sonu:"; Get-Content $log -Tail 8 | ForEach-Object { Write-Host $_ }; return $false }
  $r = ([xml](Get-Content -LiteralPath $xml -Raw -Encoding UTF8)).'test-run'
  $bad = @($r.SelectNodes('//test-case') | Where-Object { $_.result -in 'Failed','Error' })
  foreach ($c in $bad) {
    $m = ("$($c.failure.message.InnerText)$($c.failure.message.'#cdata-section')").Trim().Split("`n")[0]
    if ($m.Length -gt 300) { $m = $m.Substring(0,300) }
    Write-Host "BAŞARISIZ: $($c.fullname) | $m"
  }
  Write-Host "${Plat}: $($r.result) toplam=$($r.total) geçti=$($r.passed) kaldı=$($r.failed) atlandı=$($r.skipped)"
  return (($bad.Count -eq 0) -and ([int]$r.failed -eq 0))
}

if ($Mode -in 'edit','all') { if (-not (Invoke-Tests 'EditMode')) { $RC = 1 } }
if ($Mode -eq 'play')       { if (-not (Invoke-Tests 'PlayMode')) { $RC = 1 } }
exit $RC
