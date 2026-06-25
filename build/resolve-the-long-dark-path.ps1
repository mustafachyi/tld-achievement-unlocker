param(
    [Parameter(Mandatory = $true)]
    [string]$AppId
)

$ErrorActionPreference = 'Stop'

function ConvertFrom-VdfPath {
    param([string]$Value)

    return $Value.Replace('\\', '\').Replace('\"', '"')
}

function Get-SteamRoot {
    $registryPaths = @(
        'HKCU:\Software\Valve\Steam',
        'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam',
        'HKLM:\SOFTWARE\Valve\Steam'
    )

    foreach ($registryPath in $registryPaths) {
        if (!(Test-Path $registryPath)) {
            continue
        }

        $properties = Get-ItemProperty -Path $registryPath

        foreach ($propertyName in @('SteamPath', 'InstallPath')) {
            $path = $properties.$propertyName

            if (![string]::IsNullOrWhiteSpace($path) -and (Test-Path $path)) {
                return (Resolve-Path $path).Path
            }
        }
    }

    $defaultPaths = @()

    if (![string]::IsNullOrWhiteSpace(${env:ProgramFiles(x86)})) {
        $defaultPaths += Join-Path ${env:ProgramFiles(x86)} 'Steam'
    }

    if (![string]::IsNullOrWhiteSpace($env:ProgramFiles)) {
        $defaultPaths += Join-Path $env:ProgramFiles 'Steam'
    }

    foreach ($defaultPath in $defaultPaths) {
        if (Test-Path $defaultPath) {
            return (Resolve-Path $defaultPath).Path
        }
    }

    throw 'Steam installation was not found.'
}

function Add-LibraryRoot {
    param(
        [System.Collections.Generic.List[string]]$LibraryRoots,
        [System.Collections.Generic.HashSet[string]]$LibraryRootKeys,
        [string]$Path
    )

    if ([string]::IsNullOrWhiteSpace($Path) -or !(Test-Path $Path)) {
        return
    }

    $resolvedPath = (Resolve-Path $Path).Path

    if ($LibraryRootKeys.Add($resolvedPath)) {
        $LibraryRoots.Add($resolvedPath)
    }
}

function Get-SteamLibraryRoots {
    param([string]$SteamRoot)

    $libraryRoots = [System.Collections.Generic.List[string]]::new()
    $libraryRootKeys = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

    Add-LibraryRoot $libraryRoots $libraryRootKeys $SteamRoot

    $libraryFilePath = Join-Path $SteamRoot 'steamapps\libraryfolders.vdf'

    if (!(Test-Path $libraryFilePath)) {
        return $libraryRoots
    }

    foreach ($line in [System.IO.File]::ReadLines($libraryFilePath)) {
        if ($line -match '"path"\s+"([^"]+)"') {
            Add-LibraryRoot $libraryRoots $libraryRootKeys (ConvertFrom-VdfPath $matches[1])
            continue
        }

        if ($line -match '"\d+"\s+"([^"]+)"') {
            Add-LibraryRoot $libraryRoots $libraryRootKeys (ConvertFrom-VdfPath $matches[1])
        }
    }

    return $libraryRoots
}

function Get-InstallDirectoryName {
    param([string]$ManifestPath)

    foreach ($line in [System.IO.File]::ReadLines($ManifestPath)) {
        if ($line -match '"installdir"\s+"([^"]+)"') {
            return ConvertFrom-VdfPath $matches[1]
        }
    }

    return $null
}

$steamRoot = Get-SteamRoot
$libraryRoots = Get-SteamLibraryRoots $steamRoot

foreach ($libraryRoot in $libraryRoots) {
    $manifestPath = Join-Path $libraryRoot "steamapps\appmanifest_$AppId.acf"

    if (!(Test-Path $manifestPath)) {
        continue
    }

    $installDirectoryName = Get-InstallDirectoryName $manifestPath

    if ([string]::IsNullOrWhiteSpace($installDirectoryName)) {
        continue
    }

    $gamePath = Join-Path (Join-Path $libraryRoot 'steamapps\common') $installDirectoryName
    $executablePath = Join-Path $gamePath 'tld.exe'
    $dataPath = Join-Path $gamePath 'tld_Data'
    $melonLoaderPath = Join-Path $gamePath 'MelonLoader\net6\MelonLoader.dll'

    if ((Test-Path $executablePath) -and (Test-Path $dataPath) -and (Test-Path $melonLoaderPath)) {
        Write-Output (Resolve-Path $gamePath).Path
        exit 0
    }
}

throw "The Long Dark Steam app $AppId was not found with a valid MelonLoader installation."