param([string]$Ymm4Directory)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'common.ps1')
$Ymm4Directory=Resolve-Ymm4Directory -Candidate $Ymm4Directory -ProjectRoot $projectRoot
$runtime=Get-Ymm4Runtime $Ymm4Directory
$target=($runtime -replace '\.0$','')
Push-Location -LiteralPath $projectRoot
try {
 & dotnet build src/AIVoice2Bridge.YMM4/AIVoice2Bridge.YMM4.csproj -c Release --nologo "-p:Ymm4Directory=$Ymm4Directory" "-p:Ymm4Runtime=$runtime"
 if($LASTEXITCODE){throw 'YMM4 plugin build failed'}
 $package=Join-Path $projectRoot "dist\$target\package"
 New-Item -ItemType Directory -Force -Path $package | Out-Null
 $dll=Join-Path $projectRoot "src\AIVoice2Bridge.YMM4\bin\Release\$runtime-windows10.0.19041.0\AIVoice2Bridge.YMM4.dll"
 Copy-Item -LiteralPath $dll -Destination (Join-Path $package 'AIVoice2Bridge.YMM4.dll') -Force
 Copy-Item -LiteralPath docs/INSTALLATION.md -Destination (Join-Path $package 'README.md') -Force
 Copy-Item -LiteralPath docs/INSTALLATION.ja.md -Destination (Join-Path $package 'README.ja.md') -Force
 Copy-Item -LiteralPath docs/INSTALLATION.en.md -Destination (Join-Path $package 'README.en.md') -Force
 Copy-Item -LiteralPath LICENSE -Destination (Join-Path $package 'LICENSE') -Force
 $hash=(Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash.ToLowerInvariant()
 Set-Content -LiteralPath (Join-Path $package 'SHA256.txt') -Value ($hash+'  AIVoice2Bridge.YMM4.dll') -Encoding ascii
 $version=([xml](Get-Content -LiteralPath src/AIVoice2Bridge.YMM4/AIVoice2Bridge.YMM4.csproj -Raw)).Project.PropertyGroup.Version
 $ymmVersion=(Get-Item -LiteralPath (Join-Path $Ymm4Directory 'YukkuriMovieMaker.exe')).VersionInfo.FileVersion
 $revision=(& git rev-parse HEAD).Trim()
 if($LASTEXITCODE){throw 'Source revision is unavailable'}
 @{version=$version;protocol=2;ymm4_build_sdk_version=$ymmVersion;target_runtime=$runtime;verified_editor_versions=@('2.13.0','2.14.1');source_commit=$revision;dll_sha256=$hash}|ConvertTo-Json|
  Set-Content -LiteralPath (Join-Path $package 'release.json') -Encoding utf8
 $zip=Join-Path $projectRoot "dist\AIVoice2Bridge.YMM4-$version-$target.zip"
 Compress-Archive -LiteralPath (Join-Path $package 'AIVoice2Bridge.YMM4.dll'),(Join-Path $package 'README.md'),(Join-Path $package 'README.ja.md'),(Join-Path $package 'README.en.md'),(Join-Path $package 'SHA256.txt'),(Join-Path $package 'release.json'),(Join-Path $package 'LICENSE') -DestinationPath $zip -Force
 $ymme=Join-Path $projectRoot "dist\AIVoice2Bridge.YMM4-$version-$target.ymme"
 Copy-Item -LiteralPath $zip -Destination $ymme -Force
 @($zip,$ymme)|ForEach-Object {((Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant())+'  '+[IO.Path]::GetFileName($_)}|
  Set-Content -LiteralPath (Join-Path $projectRoot "dist\SHA256SUMS-$target.txt") -Encoding ascii
 Write-Output "Plugin DLL SHA256: $hash"
} finally {Pop-Location}
