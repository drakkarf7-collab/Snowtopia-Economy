param([string]$Dossier = '')
# Installe Snowtopia Economy dans le dossier du jeu. Ne modifie aucun fichier d'origine du jeu.
$ErrorActionPreference = 'Stop'
$source = Join-Path (Split-Path $PSScriptRoot -Parent) 'fichiers'

function Test-Jeu([string]$d) { return $d -and (Test-Path -LiteralPath (Join-Path $d 'Snowtopia.exe')) }

function Find-Jeu {
    $steam = @()
    foreach ($k in 'HKCU:\Software\Valve\Steam', 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam', 'HKLM:\SOFTWARE\Valve\Steam') {
        $r = Get-ItemProperty $k -ErrorAction SilentlyContinue
        if ($r.SteamPath) { $steam += $r.SteamPath }
        if ($r.InstallPath) { $steam += $r.InstallPath }
    }
    $biblio = @($steam)
    foreach ($s in $steam) {
        $vdf = Join-Path $s 'steamapps\libraryfolders.vdf'
        if (Test-Path -LiteralPath $vdf) {
            foreach ($m in [regex]::Matches([IO.File]::ReadAllText($vdf), '"path"\s+"([^"]+)"')) { $biblio += $m.Groups[1].Value.Replace('\\', '\') }
        }
    }
    foreach ($b in $biblio) {
        $d = Join-Path ($b.Replace('/', '\')) 'steamapps\common\Snowtopia'
        if (Test-Jeu $d) { return $d }
    }
    return $null
}

try {
    Write-Host ''
    Write-Host '=== Snowtopia Economy ===' -ForegroundColor Cyan
    if (-not (Test-Path -LiteralPath (Join-Path $source 'BepInEx\plugins\SnowtopiaEconomy\SnowtopiaEconomy.dll'))) {
        throw "Les fichiers du mod sont introuvables. Extrais d'abord tout le .zip, puis relance INSTALLER.bat."
    }
    if (Get-Process Snowtopia -ErrorAction SilentlyContinue) { throw 'Snowtopia est ouvert. Ferme le jeu, puis relance INSTALLER.bat.' }

    if (-not $Dossier) { $Dossier = Find-Jeu }
    if (-not $Dossier) {
        Write-Host "Jeu non trouvé automatiquement : choisis le dossier qui contient Snowtopia.exe."
        Add-Type -AssemblyName System.Windows.Forms
        $f = New-Object System.Windows.Forms.FolderBrowserDialog
        $f.Description = 'Choisis le dossier qui contient Snowtopia.exe'
        if ($f.ShowDialog() -eq 'OK') { $Dossier = $f.SelectedPath }
    }
    if (-not (Test-Jeu $Dossier)) { throw "Snowtopia.exe n'est pas dans ce dossier. Rien n'a été installé." }
    Write-Host "Dossier du jeu : $Dossier"

    if (Test-Path -LiteralPath (Join-Path $Dossier 'BepInEx\core\BepInEx.dll')) {
        Write-Host 'BepInEx est déjà installé : je le garde et j''ajoute seulement le mod.'
        $cible = Join-Path $Dossier 'BepInEx\plugins\SnowtopiaEconomy'
        New-Item -ItemType Directory -Force -Path $cible | Out-Null
        Copy-Item -Path (Join-Path $source 'BepInEx\plugins\SnowtopiaEconomy\*') -Destination $cible -Recurse -Force
    }
    elseif (Test-Path -LiteralPath (Join-Path $Dossier 'winhttp.dll')) {
        throw "Un autre chargeur de mods (winhttp.dll) est déjà présent. Rien n'a été installé, pour ne pas le casser."
    }
    else {
        Copy-Item -Path (Join-Path $source '*') -Destination $Dossier -Recurse -Force
    }

    $a = Get-FileHash -LiteralPath (Join-Path $source 'BepInEx\plugins\SnowtopiaEconomy\SnowtopiaEconomy.dll')
    $b = Get-FileHash -LiteralPath (Join-Path $Dossier 'BepInEx\plugins\SnowtopiaEconomy\SnowtopiaEconomy.dll')
    if ($a.Hash -ne $b.Hash) { throw 'La copie est incomplète. Relance INSTALLER.bat.' }
    Write-Host ''
    Write-Host 'Installation réussie ! Lance Snowtopia depuis Steam.' -ForegroundColor Green
    exit 0
}
catch [System.UnauthorizedAccessException] {
    Write-Host "Windows refuse l'écriture dans le dossier du jeu. Fais un clic droit sur INSTALLER.bat, puis Exécuter en tant qu'administrateur." -ForegroundColor Red
    exit 1
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
