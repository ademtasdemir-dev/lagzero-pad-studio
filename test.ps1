param([string]$Out = "$env:TEMP\PadStudioTest")
# Baut das Programm und startet den Selbsttest (schreibt nichts ins Pad)
Set-Location $PSScriptRoot
$b = dotnet build -c Release -nologo -v q 2>&1 | ForEach-Object { "$_" } | Select-Object -Unique
$b | Where-Object { $_ -match 'error|warning' } | ForEach-Object { $_ -replace ' \[C:.*','' }
if ($LASTEXITCODE -ne 0) { exit 1 }
if (Test-Path $Out) { Get-ChildItem $Out -Recurse -File | Remove-Item -Force }
$p = Start-Process "bin\Release\net48\LAGZERO Pad Studio.exe" -ArgumentList '--selftest', "`"$Out`"" -PassThru
if (-not $p.WaitForExit(90000)) { $p.Kill(); 'ZEIT ABGELAUFEN' }
Get-Content "$Out\ergebnis.txt" -Encoding UTF8 | Where-Object { $_ -notmatch '^OK' }
