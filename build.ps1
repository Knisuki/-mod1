param(
    [Parameter(Mandatory = $true)]
    [string]$GameDir
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'Modding\AbyssalAngler\AbyssalAngler.csproj'
if (-not (Test-Path (Join-Path $GameDir 'Probably Stolen_Data\Managed\Assembly-CSharp.dll'))) {
    throw "Can't find Assembly-CSharp.dll under '$GameDir'. Pass the game root folder containing Probably Stolen.exe."
}
dotnet build $project -c Release "-p:GameDir=$GameDir" '-p:InstallMod=true'
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }
Write-Host 'Build complete. Start the game, activate 深空钓客 in the Mods menu, then test on a throwaway save.'
