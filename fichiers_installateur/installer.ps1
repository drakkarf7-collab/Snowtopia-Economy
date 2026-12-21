param([string]$Dossier = '')
# Installe Snowtopia Economy dans le dossier du jeu. Ne modifie aucun fichier d'origine du jeu.
$ErrorActionPreference = 'Stop'
$fr = (Get-UICulture).TwoLetterISOLanguageName -eq 'fr'
if ($env:SNOWTOPIA_LANG) { $fr = $env:SNOWTOPIA_LANG -eq 'fr' }
function T([string]$f, [string]$e) { if ($fr) { $f } else { $e } }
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
        throw (T "Les fichiers du mod sont introuvables. Extrais d'abord tout le .zip, puis relance INSTALLER.bat." "The mod files are missing. Extract the whole .zip first, then run INSTALLER.bat again.")
    }
    if (Get-Process Snowtopia -ErrorAction SilentlyContinue) { throw (T 'Snowtopia est ouvert. Ferme le jeu, puis relance INSTALLER.bat.' 'Snowtopia is running. Close the game, then run INSTALLER.bat again.') }

    if (-not $Dossier) { $Dossier = Find-Jeu }
    if (-not $Dossier) {
        Write-Host (T "Jeu non trouvé automatiquement : choisis le dossier qui contient Snowtopia.exe." "Game not found automatically: choose the folder that contains Snowtopia.exe.")
        Add-Type -AssemblyName System.Windows.Forms
        $f = New-Object System.Windows.Forms.FolderBrowserDialog
        $f.Description = T 'Choisis le dossier qui contient Snowtopia.exe' 'Choose the folder that contains Snowtopia.exe'
        if ($f.ShowDialog() -eq 'OK') { $Dossier = $f.SelectedPath }
    }
    if (-not (Test-Jeu $Dossier)) { throw (T "Snowtopia.exe n'est pas dans ce dossier. Rien n'a été installé." "Snowtopia.exe is not in this folder. Nothing was installed.") }
    Write-Host (T "Dossier du jeu : $Dossier" "Game folder: $Dossier")

    if (Test-Path -LiteralPath (Join-Path $Dossier 'BepInEx\core\BepInEx.dll')) {
        Write-Host (T 'BepInEx est déjà installé : je le garde et j''ajoute seulement le mod.' 'BepInEx is already installed: keeping it and adding only the mod.')
        $cible = Join-Path $Dossier 'BepInEx\plugins\SnowtopiaEconomy'
        New-Item -ItemType Directory -Force -Path $cible | Out-Null
        Copy-Item -Path (Join-Path $source 'BepInEx\plugins\SnowtopiaEconomy\*') -Destination $cible -Recurse -Force
    }
    elseif (Test-Path -LiteralPath (Join-Path $Dossier 'winhttp.dll')) {
        throw (T "Un autre chargeur de mods (winhttp.dll) est déjà présent. Rien n'a été installé, pour ne pas le casser." "Another mod loader (winhttp.dll) is already there. Nothing was installed, so it doesn't break.")
    }
    else {
        Copy-Item -Path (Join-Path $source '*') -Destination $Dossier -Recurse -Force
    }

    $a = Get-FileHash -LiteralPath (Join-Path $source 'BepInEx\plugins\SnowtopiaEconomy\SnowtopiaEconomy.dll')
    $b = Get-FileHash -LiteralPath (Join-Path $Dossier 'BepInEx\plugins\SnowtopiaEconomy\SnowtopiaEconomy.dll')
    if ($a.Hash -ne $b.Hash) { throw (T 'La copie est incomplète. Relance INSTALLER.bat.' 'The copy is incomplete. Run INSTALLER.bat again.') }
    Write-Host ''
    Write-Host (T 'Installation réussie ! Lance Snowtopia depuis Steam.' 'Installed! Start Snowtopia from Steam.') -ForegroundColor Green
    exit 0
}
catch [System.UnauthorizedAccessException] {
    Write-Host (T "Windows refuse l'écriture dans le dossier du jeu. Fais un clic droit sur INSTALLER.bat, puis Exécuter en tant qu'administrateur." "Windows won't allow writing to the game folder. Right-click INSTALLER.bat, then Run as administrator.") -ForegroundColor Red
    exit 1
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
