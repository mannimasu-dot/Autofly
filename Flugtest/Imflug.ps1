# Neubau im Flug (nur ASCII): Simulator pausieren, AutoFly neu bauen und starten, Zielwerte aus dem Flugzustand setzen,
# AP/ALT/HDG/A-THR einschalten und erst danach die Pause aufheben. Das Flugzeug wird NICHT versetzt.
# Aufruf: .\Flugtest\Imflug.ps1 [-Zusatz name] [-SkipBuild] [-LogSeconds 600] [-Hoehe 3000] [-Kurs 264] [-Ias 170]
param(
	[string]$Zusatz = 'imflug',
	[switch]$SkipBuild,
	[int]$LogSeconds = 600,
	[int]$Hoehe = -1,
	[int]$Kurs = -1,
	[int]$Ias = -1,
	[switch]$OhneAthr
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$repo = Split-Path -Parent $here
$probe = "$here\Probe\bin\x64\Release\net10.0\probe.exe"
$appDir = "$repo\bin\x64\Debug\net10.0-windows"
$app = "$appDir\AutoFly.exe"
$marker = "$env:TEMP\autofly_flugtest_weiter.pid"
function Log([string]$m) { Write-Host ("{0} {1}" -f (Get-Date -Format 'HH:mm:ss'), $m) }
. "$here\drv.ps1"

if (-not (Test-Path $probe)) { throw 'probe.exe fehlt' }
$stamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
$out = "$repo\Protokoll\${stamp}_Imflug_$Zusatz"
New-Item -ItemType Directory -Path $out | Out-Null

# 1. Flugzustand lesen (vor der Pause, im Pausenzustand liefert der Logger keine Zeilen). Sind -Hoehe, -Kurs und -Ias gegeben, entfaellt das.
if ($Hoehe -ge 0 -and $Kurs -ge 0 -and $Ias -ge 0) {
	$alt = $Hoehe; $hdg = $Kurs; $spd = $Ias
	Log "Zielwerte vorgegeben: $alt ft / $hdg / $spd kt"
} else {
$tmp = "$env:TEMP\imflug_state.csv"
if (Test-Path $tmp) { Remove-Item $tmp }
$pr = Start-Process $probe -ArgumentList "`"$tmp`"", '4', 'watch-n1', 'no-debug' -PassThru -WindowStyle Hidden
[void]$pr.WaitForExit(12000)
$row = Import-Csv $tmp | Select-Object -Last 1
if (-not $row) { throw 'Keine Telemetrie (Simulator pausiert? Dann -Hoehe, -Kurs und -Ias angeben)' }
if ([int]$row.onGround -eq 1) { throw 'Flugzeug am Boden: dieser Ablauf ist fuer den Flug gedacht' }
$alt = if ($Hoehe -ge 0) { $Hoehe } else { [int]([Math]::Round([double]$row.alt / 100) * 100) }
$hdg = if ($Kurs -ge 0) { $Kurs } else { ([int][Math]::Round([double]$row.hdgMag) % 360 + 360) % 360 }
$spd = if ($Ias -ge 0) { $Ias } else { [int][Math]::Round([double]$row.ias) }
Log ("Flugzustand: {0:N0} ft, Kurs {1:N0}, IAS {2:N0} -> Ziele {3} ft / {4} / {5} kt" -f [double]$row.alt, [double]$row.hdgMag, [double]$row.ias, $alt, $hdg, $spd)
}

# 2. Pause
$p = & $probe pause on
if ("$p" -notmatch 'pause=1') { throw "Pause nicht gesetzt: $p" }
Log 'Simulator pausiert'

# 3. AutoFly beenden (das Flugzeug steht in der Pause)
foreach ($proc in @(Get-Process AutoFly -ErrorAction SilentlyContinue)) { Stop-Process -Id $proc.Id }
Start-Sleep 2
Remove-Item $marker -Force -ErrorAction SilentlyContinue

# 4. Bauen
if (-not $SkipBuild) {
	Log 'Build AutoFly'
	Set-Location $repo
	$b = dotnet build AutoFly.csproj -c Debug -p:Platform=x64 --nologo -v q 2>&1 | Select-String 'error|Fehler'
	if ($LASTEXITCODE -ne 0) {
		$b | Select-Object -First 5 | ForEach-Object { Log $_.Line }
		& $probe pause off | Out-Null
		throw 'BUILD FAILED (Pause wurde aufgehoben, Flugzeug fliegt ohne AP!)'
	}
}

# 5. Protokollierung und AutoFly starten
$dbwin = Start-Process python -ArgumentList "`"$here\dbwin.py`"", "`"$out\debug_raw.txt`"", "$LogSeconds" -PassThru -WindowStyle Hidden
$logger = Start-Process $probe -ArgumentList "`"$out\flugdaten.csv`"", "$LogSeconds", 'watch-n1', 'no-debug' -PassThru -WindowStyle Hidden
Set-Location $appDir
$appProc = Start-Process $app -PassThru
Set-Content $marker $appProc.Id
Set-Location $out
Log "AutoFly gestartet (PID $($appProc.Id)), Protokoll: $out"
$ready = $false
for ($i = 0; $i -lt 40 -and -not $ready; $i++) {
	Start-Sleep 1
	try { if (Find-AfByName 'AP') { $ready = $true } } catch { }
}
if (-not $ready) { & $probe pause off | Out-Null; throw 'AutoFly-Fenster nicht gefunden (Pause aufgehoben)' }
Start-Sleep 6

function Get-LogState([string]$key) {
	$f = "$out\debug_raw.txt"
	if (-not (Test-Path $f)) { return $null }
	try {
		$m = Select-String -Path $f -Pattern ('\[Autopilot\] ' + $key + ':(True|False)') -Encoding UTF8 | Select-Object -Last 1
		if ($m) { return ($m.Matches[0].Groups[1].Value -eq 'True') }
	} catch { }
	return $null
}

# 6. Zielwerte setzen und AP einschalten, noch in der Pause (die Regelung beginnt mit dem ersten Bild nach der Pause)
try {
	if (-not (Set-AfAltVerified $alt)) { Log "Warnung: Hoehe $alt nicht bestaetigt" }
	if (-not (Set-AfHdgVerified $hdg)) { Log "Warnung: Kurs $hdg nicht bestaetigt" }
	if (-not (Set-AfIasVerified $spd)) { Log "Warnung: IAS $spd nicht bestaetigt" }
	foreach ($n in @('AP', 'ALT', 'HDG')) {
		for ($k = 0; $k -lt 3; $k++) {
			if ((Get-LogState $n) -eq $true) { break }
			Click-Af $n
			Start-Sleep -Milliseconds 1200
		}
	}
	for ($k = 0; $k -lt 4 -and -not $OhneAthr; $k++) {
		if ((Get-LogState 'A/THR') -eq $true) { break }
		Click-Af 'Automatische Schubregelung'
		Start-Sleep -Milliseconds 1500
	}
	Log ("Zustand: AP={0} ALT={1} HDG={2} A/THR={3}" -f (Get-LogState 'AP'), (Get-LogState 'ALT'), (Get-LogState 'HDG'), (Get-LogState 'A/THR'))
} catch {
	Log "Fehler beim Einschalten: $($_.Exception.Message)"
	& $probe pause off | Out-Null
	throw
}

# 7. Pause aufheben; die A/THR nimmt AutoFly in der Pause teils nicht an (keine frischen Daten), dann im Flug nachholen
$p = & $probe pause off
Log "Pause aufgehoben: $p"
if (-not $OhneAthr -and (Get-LogState 'A/THR') -ne $true) {
	for ($k = 0; $k -lt 4; $k++) {
		Start-Sleep -Milliseconds 1500
		Click-Af 'Automatische Schubregelung'
		Start-Sleep -Milliseconds 1500
		if ((Get-LogState 'A/THR') -eq $true) { break }
	}
	Log ("Nach der Pause: A/THR={0}" -f (Get-LogState 'A/THR'))
}
Log "Fertig. Telemetrie: $out\flugdaten.csv, AutoFly laeuft weiter (PID $($appProc.Id))."
