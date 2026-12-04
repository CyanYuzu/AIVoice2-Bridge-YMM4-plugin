param([string]$Ymm4Directory)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
$dist=Join-Path $projectRoot 'dist'
. (Join-Path $PSScriptRoot 'common.ps1')
$Ymm4Directory=Resolve-Ymm4Directory -Candidate $Ymm4Directory -ProjectRoot $projectRoot
$runtime=Get-Ymm4Runtime $Ymm4Directory
$target=($runtime -replace '\.0$','')
$version=([xml](Get-Content -LiteralPath (Join-Path $projectRoot 'src/AIVoice2Bridge.YMM4/AIVoice2Bridge.YMM4.csproj') -Raw)).Project.PropertyGroup.Version
$zip=Join-Path $dist "AIVoice2Bridge.YMM4-$version-$target.zip"
$ymme=Join-Path $dist "AIVoice2Bridge.YMM4-$version-$target.ymme"
if((Get-FileHash -LiteralPath $zip).Hash -ne (Get-FileHash -LiteralPath $ymme).Hash){throw 'YMME differs from ZIP'}
$run=Join-Path $projectRoot ('build\release-validation\'+[guid]::NewGuid().ToString('N'))
Expand-Archive -LiteralPath $zip -DestinationPath $run
$expectedNames=@('AIVoice2Bridge.YMM4.dll','README.md','README.ja.md','README.en.md','SHA256.txt','release.json','LICENSE')
$actualNames=@(Get-ChildItem -LiteralPath $run -File|Select-Object -ExpandProperty Name)
if(Compare-Object ($expectedNames|Sort-Object) ($actualNames|Sort-Object)){throw 'Unexpected plugin package contents'}
$manifest=Get-Content -LiteralPath (Join-Path $run 'release.json') -Raw | ConvertFrom-Json
if($manifest.target_runtime -cne $runtime){throw 'Package targets the wrong YMM4 runtime'}
if((Get-FileHash -LiteralPath (Join-Path $run 'LICENSE')).Hash -ne (Get-FileHash -LiteralPath (Join-Path $projectRoot 'LICENSE')).Hash){throw 'Package license differs from repository'}
$dll=Join-Path $run 'AIVoice2Bridge.YMM4.dll'
$expected=(Get-Content -LiteralPath (Join-Path $run 'SHA256.txt') -Raw).Trim().Split(' ')[0]
if((Get-FileHash -LiteralPath $dll).Hash.ToLowerInvariant() -ne $expected){throw 'Extracted DLL hash mismatch'}
$accepted=Join-Path $projectRoot 'build\acceptance\AIVoice2Bridge.YMM4.dll'
if(!(Test-Path -LiteralPath $accepted) -or (Get-FileHash -LiteralPath $accepted).Hash.ToLowerInvariant() -ne $expected){throw 'Acceptance host did not test this exact payload'}
$summary=@{target_runtime=$runtime;zip_equals_ymme=$true;archive_entries=$actualNames;dll_sha256=$expected;acceptance_payload_matches=$true;installer_gui_exercised=$false}
New-Item -ItemType Directory -Path (Join-Path $projectRoot 'evidence') -Force|Out-Null
$summary|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $projectRoot "evidence\release-package-$target.json") -Encoding utf8
Write-Output 'PASS package contents, YMME format and exact tested DLL'
