<#
.SYNOPSIS
    Siirtaa UniversalPatcherin Source-juuren tiedostot alikansioihin ja paivittaa UniversalPatcher.csproj-polut.

.DESCRIPTION
    - Siirtaa kunkin perusnimen tiedostot: <nimi>.cs, <nimi>.Designer.cs, <nimi>.resx
    - Kayttaa 'git mv' -komentoa jos Source on git-repossa (historia sailyy), muuten Move-Item.
    - Paivittaa csproj:n Include="..."-polut. DependentUpon-arvot ovat pelkkia tiedostonimia, joten ne eivat muutu.
    - Korjaa siirrettyjen .resx-tiedostojen suhteelliset ResXFileRef-polut (esim. ..\Resources\x.png -> ..\..\Resources\x.png).
    - Namespaceihin ei kosketa (kaikki pysyy namespace UniversalPatcher).
    - Ilman -Apply-valitsinta ajetaan kuivaharjoitus: mitaan ei muuteta, vain raportoidaan.

.PARAMETER SourceDir
    Source-kansio. Oletus: skriptin vieressa oleva Source-kansio.

.PARAMETER Apply
    Tee muutokset oikeasti.

.PARAMETER Cleanup
    Poista lisaksi orpo GDISpeedometer.cs (juuressa, ei kaanneta), *.bak ja app.config.old.

.EXAMPLE
    .\Reorganize-Source.ps1                 # kuivaharjoitus
    .\Reorganize-Source.ps1 -Apply          # siirto
    .\Reorganize-Source.ps1 -Apply -Cleanup # siirto + siivous
#>
[CmdletBinding()]
param(
    [string]$SourceDir = (Join-Path $PSScriptRoot 'Source'),
    [switch]$Apply,
    [switch]$Cleanup
)

$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------------------
# Kansiojako. Muokkaa vapaasti ennen ajoa. Juureen jaavat tiedostot, joita ei
# ole listattu (Program.cs, FrmMain, AboutBox1, frmSplashScreen, frmCredits,
# UpatcherSettings.cs).
# ---------------------------------------------------------------------------
$Map = [ordered]@{
    'Core' = @(
        'PcmFile','PcmPlatform','TableData','TableInfo','SegmentConfig','SegmentInfo',
        'SegmentSeek','StaticSegmentInfo','AutoDetect','Units','UnitConversion',
        'XmlPaths','TunerPaths','ReDo','CvnDB'
    )
    'Tuner' = @(
        'frmTuner','frmTunerMain','frmTableEditor','frmTableVis','frmTableVisDouble',
        'frmTableVisDouble_HexView','frmTdEditor','frmTableSelector','frmTableHeaders',
        'frmTableDescription','frmSelectTableDataProperties','frmMassCopyTables',
        'frmMassModifyTableData','frmSelectMassTarget','frmPasteSpecial','frmSortColumns',
        'frmHistogram','Histogram','frmMapSession','frmRedo','TreeParts','TunerTheme',
        'frmGraphics'
    )
    'Patcher' = @(
        'frmPatcher','PatcherFunctions','frmManualPatch','frmPatchSelector',
        'frmExtractSegments','frmSwapSegmentList','frmSegmenList','frmSegmentSettings',
        'frmEditSegmentAddr','frmEditAddress','frmEditDetectAddress','frmEditExtra',
        'frmEditFlag','frmCheckword','frmAutodetect','frmHeaderSetup','frmHdrSetup',
        'frmVisualSegments','frmSearchSegment','frmMassCompare','frmHexDiff',
        'frmByteSwap','frmExtraOffset'
    )
    'Search' = @(
        'TableSeek','TableSeekGenerator','tableSearch','frmSearchTables','frmSearchText',
        'pidSearch','DtcSearch','frmSetDTC','SubroutineMatcher','ComputeSimilarity',
        'V6crossref'
    )
    'Checksum' = @(
        'ChecksumSearcher','Crc','Ngc3Checksum','frmChecksumResearch','frmChecksumResults'
    )
    'FileFormats' = @(
        'xdf','IntelHex','SRecord','SGM','PhzFile','frmSelectPhzController',
        'EfiLiveTunFile','TunerCatCalFile','ForeignFormatPlugin','GmEeprom','DBC',
        'TinyTuner','frmImportFile','frmImportLogFile'
    )
    'Disassembly' = @(
        'Hc11Library','OpcodeLibrary','CpuIdentifyForm'
    )
    'Math' = @(
        'MathConverter','MathParser','RootFinding','SavingMath'
    )
    'Controls' = @(
        'HexPanel','HexViewControl','BarGraph','MyCheckBox','TreeViewMS',
        'ListViewSorter','VerticalProgressBar'
    )
    'Dialogs' = @(
        'frmAsk','frmData','frmPropertyEditor','FileSelectDialog','ConfigSelectDialog',
        'frmFileSelection','frmCreateShortcuts','frmMoreSettings','frmEditXML',
        'frmRenameXML','frmDB','frmEditPairs'
    )
    'Utils' = @(
        'Helpers','ExtensionMethods','Debug','UPLogger','Serializer','TimestampFormat',
        'win32'
    )
}

$Suffixes = @('.cs', '.Designer.cs', '.resx')

# ---------------------------------------------------------------------------
function Write-Step($msg, $color = 'Gray') { Write-Host $msg -ForegroundColor $color }

if (-not (Test-Path $SourceDir -PathType Container)) { throw "Source-kansiota ei loydy: $SourceDir" }
$SourceDir = (Resolve-Path $SourceDir).Path
$CsprojPath = Join-Path $SourceDir 'UniversalPatcher.csproj'
if (-not (Test-Path $CsprojPath)) { throw "UniversalPatcher.csproj puuttuu: $CsprojPath" }

if ($Apply) { Write-Step "TILA: muutokset tehdaan" 'Yellow' }
else        { Write-Step "TILA: kuivaharjoitus (lisaa -Apply tehdaksesi muutokset)" 'Cyan' }

# Tarkista ettei nimi ole kahdessa kansiossa
$seen = @{}
foreach ($folder in $Map.Keys) {
    foreach ($base in $Map[$folder]) {
        $k = $base.ToLowerInvariant()
        if ($seen.ContainsKey($k)) { throw "'$base' on listattu kahdesti: $($seen[$k]) ja $folder" }
        $seen[$k] = $folder
    }
}

# Git?
$UseGit = $false
if (Get-Command git -ErrorAction SilentlyContinue) {
    $null = & git -C $SourceDir rev-parse --is-inside-work-tree 2>$null
    if ($LASTEXITCODE -eq 0) { $UseGit = $true }
}
Write-Step ("Git: " + $(if ($UseGit) { 'kaytossa (git mv)' } else { 'ei kaytossa (Move-Item)' }))

$dirty = $null
if ($UseGit) {
    $dirty = & git -C $SourceDir status --porcelain -- . 2>$null
    if ($dirty) {
        Write-Step "VAROITUS: Source-kansiossa on committaamattomia muutoksia. Suositus: commitoi ne ensin, jotta siirto on oma committinsa." 'Yellow'
    }
}

# Kerataan siirrot: rootin oikeat tiedostonimet (case-insensitive haku)
$rootFiles = @{}
Get-ChildItem -LiteralPath $SourceDir -File | ForEach-Object { $rootFiles[$_.Name.ToLowerInvariant()] = $_.Name }

$moves   = New-Object System.Collections.Generic.List[object]
$missing = New-Object System.Collections.Generic.List[string]
foreach ($folder in $Map.Keys) {
    foreach ($base in $Map[$folder]) {
        $found = $false
        foreach ($suf in $Suffixes) {
            $k = ($base + $suf).ToLowerInvariant()
            if ($rootFiles.ContainsKey($k)) {
                $name = $rootFiles[$k]
                $moves.Add([pscustomobject]@{ Name = $name; Folder = $folder })
                if ($suf -eq '.cs') { $found = $true }
            }
        }
        if (-not $found) { $missing.Add("$folder\$base.cs") }
    }
}

if ($missing.Count -gt 0) {
    Write-Step "Ei loytynyt juuresta (ohitetaan):" 'Yellow'
    $missing | ForEach-Object { Write-Step "  $_" 'Yellow' }
}

Write-Step ("Siirrettavia tiedostoja: {0}" -f $moves.Count) 'Green'
$moves | Group-Object Folder | ForEach-Object { Write-Step ("  {0,-12} {1,4} tiedostoa" -f $_.Name, $_.Count) }

# ---------------------------------------------------------------------------
# csproj-paivitys (tehdaan muistissa ensin, jotta virheet nakyvat ennen siirtoa)
# ---------------------------------------------------------------------------
$csprojBytes = [System.IO.File]::ReadAllBytes($CsprojPath)
$hasBom = ($csprojBytes.Length -ge 3 -and $csprojBytes[0] -eq 0xEF -and $csprojBytes[1] -eq 0xBB -and $csprojBytes[2] -eq 0xBF)
$csproj = [System.IO.File]::ReadAllText($CsprojPath)
$notInCsproj = New-Object System.Collections.Generic.List[string]

foreach ($m in $moves) {
    $pattern = 'Include="' + [regex]::Escape($m.Name) + '"'
    $replacement = 'Include="' + $m.Folder + '\' + $m.Name + '"'
    $rx = New-Object System.Text.RegularExpressions.Regex($pattern, 'IgnoreCase')
    $count = $rx.Matches($csproj).Count
    if ($count -eq 0) { $notInCsproj.Add($m.Name); continue }
    $csproj = $rx.Replace($csproj, $replacement.Replace('$', '$$'))
}
if ($notInCsproj.Count -gt 0) {
    Write-Step "Tiedostot joita ei ole csproj:ssa (siirretaan silti, ei kaanneta nytkaan):" 'Yellow'
    $notInCsproj | ForEach-Object { Write-Step "  $_" 'Yellow' }
}

# ---------------------------------------------------------------------------
# Siivous-lista
# ---------------------------------------------------------------------------
$cleanupFiles = @()
if ($Cleanup) {
    $orphan = Join-Path $SourceDir 'GDISpeedometer.cs'
    if (Test-Path $orphan) {
        if ($csproj -match 'Include="GDISpeedometer\.cs"') {
            Write-Step "GDISpeedometer.cs on csproj:ssa juuressa -> ei poisteta" 'Yellow'
        } else { $cleanupFiles += $orphan }
    }
    $cleanupFiles += Get-ChildItem -LiteralPath $SourceDir -Recurse -File -Filter '*.bak' |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|packages|\.vs)\\' } | ForEach-Object FullName
    $old = Join-Path $SourceDir 'app.config.old'
    if (Test-Path $old) { $cleanupFiles += $old }
    Write-Step ("Poistettavia tiedostoja (-Cleanup): {0}" -f $cleanupFiles.Count) 'Green'
    $cleanupFiles | ForEach-Object { Write-Step ("  " + $_.Substring($SourceDir.Length + 1)) }
}

if (-not $Apply) {
    Write-Step ""
    Write-Step "Kuivaharjoitus valmis. Mitaan ei muutettu." 'Cyan'
    return
}

# ---------------------------------------------------------------------------
# Toteutus
# ---------------------------------------------------------------------------
$backup = "$CsprojPath.before-reorg"
Copy-Item -LiteralPath $CsprojPath -Destination $backup -Force
Write-Step "csproj-varmuuskopio: $backup"

Push-Location $SourceDir
try {
    foreach ($folder in $Map.Keys) {
        $dir = Join-Path $SourceDir $folder
        if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
    }

    foreach ($m in $moves) {
        $src = $m.Name
        $dst = Join-Path $m.Folder $m.Name
        $moved = $false
        if ($UseGit) {
            $null = & git ls-files --error-unmatch -- $src 2>$null
            if ($LASTEXITCODE -eq 0) {
                & git mv -- $src $dst
                if ($LASTEXITCODE -ne 0) { throw "git mv epaonnistui: $src" }
                $moved = $true
            }
        }
        if (-not $moved) { Move-Item -LiteralPath $src -Destination $dst }
    }
    Write-Step "Tiedostot siirretty." 'Green'

    # .resx: korjaa suhteelliset ResXFileRef-polut (siirto yhden tason alemmas)
    $resxFixed = 0
    $rxRef = New-Object System.Text.RegularExpressions.Regex(
        '(<data\b[^>]*type="System\.Resources\.ResXFileRef[^"]*"[^>]*>\s*<value>)([^;<]+)',
        'IgnoreCase')
    foreach ($m in $moves | Where-Object { $_.Name -like '*.resx' }) {
        $path = Join-Path $SourceDir (Join-Path $m.Folder $m.Name)
        $text = [System.IO.File]::ReadAllText($path)
        $new = $rxRef.Replace($text, {
            param($match)
            $p = $match.Groups[2].Value
            if ([System.IO.Path]::IsPathRooted($p)) { return $match.Value }
            return $match.Groups[1].Value + '..\' + $p
        })
        if ($new -ne $text) {
            [System.IO.File]::WriteAllText($path, $new, (New-Object System.Text.UTF8Encoding($true)))
            $resxFixed++
            Write-Step "  ResXFileRef-polut korjattu: $($m.Folder)\$($m.Name)"
        }
    }
    if ($resxFixed -gt 0) { Write-Step "Korjattuja .resx-tiedostoja: $resxFixed" 'Green' }

    # csproj kirjoitus samalla koodauksella
    [System.IO.File]::WriteAllText($CsprojPath, $csproj, (New-Object System.Text.UTF8Encoding($hasBom)))
    if ($UseGit) { & git add -- 'UniversalPatcher.csproj' }
    Write-Step "UniversalPatcher.csproj paivitetty." 'Green'

    # Siivous
    foreach ($f in $cleanupFiles) {
        $rel = $f.Substring($SourceDir.Length + 1)
        $tracked = $false
        if ($UseGit) {
            $null = & git ls-files --error-unmatch -- $rel 2>$null
            $tracked = ($LASTEXITCODE -eq 0)
        }
        if ($tracked) { & git rm -q -- $rel } else { Remove-Item -LiteralPath $f }
        Write-Step "  poistettu: $rel"
    }
}
finally {
    Pop-Location
}

# Raportti: mita jai juureen
$left = Get-ChildItem -LiteralPath $SourceDir -File -Filter '*.cs' |
    Where-Object { $_.Name -notlike '*.Designer.cs' } | ForEach-Object Name
Write-Step ""
Write-Step "Juureen jaivat .cs-tiedostot:" 'Cyan'
$left | ForEach-Object { Write-Step "  $_" }

Write-Step ""
Write-Step "Valmis. Seuraavaksi:" 'Green'
Write-Step "  1. Avaa solution Visual Studiossa ja kaanna (Rebuild)."
Write-Step "  2. Avaa muutama lomake designerissa (esim. frmTuner, frmPatcher)."
if ($UseGit) { Write-Step "  3. git commit -m ""Reorganize Source into subfolders (no code changes)""" }
Write-Step "  Palautus ilman gitia: csproj-varmuuskopio $backup"
