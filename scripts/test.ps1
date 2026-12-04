param([string]$Ymm4Directory,[string]$ExpectedEditorVersion,[string]$SessionPath)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'common.ps1')
$Ymm4Directory=Resolve-Ymm4Directory -Candidate $Ymm4Directory -ProjectRoot $projectRoot
$runtime=Get-Ymm4Runtime $Ymm4Directory
Push-Location -LiteralPath $projectRoot
try {
 & dotnet build tests/Acceptance/Acceptance.csproj -c Release --nologo "-p:Ymm4Directory=$Ymm4Directory" "-p:Ymm4Runtime=$runtime"
 if($LASTEXITCODE){throw 'Developer acceptance host build failed'}
 $hostPath=Join-Path $projectRoot 'build\acceptance\PluginAcceptance.exe'
 $acceptanceArgs=@($projectRoot,$Ymm4Directory)
 if($ExpectedEditorVersion){$acceptanceArgs+="--editor-version=$ExpectedEditorVersion"}
 if($SessionPath){$acceptanceArgs+="--session-file=$SessionPath"}
 & $hostPath @acceptanceArgs
 if($LASTEXITCODE){throw 'Real-editor plugin acceptance failed'}
 & $hostPath $projectRoot $Ymm4Directory --cache-only
 if($LASTEXITCODE){throw 'Cached voice persistence failed'}
 & $hostPath $projectRoot $Ymm4Directory --localization-only
 if($LASTEXITCODE){throw 'Localization acceptance failed'}
} finally {Pop-Location}
