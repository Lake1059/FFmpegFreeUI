#requires -version 5.1
[CmdletBinding()]
param(
    [string]$SolutionRoot = (Split-Path -Parent $PSScriptRoot),

    [string]$OutputDirectory = (Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts\release'),

    [string]$TargetFramework = 'net11.0-windows10.0.17763.0',

    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    [switch]$TestSign,

    [switch]$SkipBuild,

    [string]$VerifySignedPath,

    [ValidateSet('test-signing', 'release-signing')]
    [string]$SigningPolicy = 'test-signing'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$MainProject = Join-Path $SolutionRoot 'FFmpegFreeUI\FFmpegFreeUI.vbproj'
$UpdaterProject = Join-Path $SolutionRoot 'Updater\Updater.vbproj'
$StageRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("FFmpegFreeUI.Publish.{0}" -f [guid]::NewGuid().ToString('N'))
$AssetNames = @('FFmpegFreeUI.x64.exe', 'FFmpegFreeUI.arm64.exe', 'Updater.exe')

function Assert-FileExists {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )

    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        throw "File not found: $Path"
    }
}

function Invoke-CheckedDotNet {
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Arguments
    )

    Write-Host "dotnet $($Arguments -join ' ')"
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet failed with exit code $LASTEXITCODE."
    }
}

function Get-VsDevCmdPath {
    $vswhere = if (${env:ProgramFiles(x86)}) {
        Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    } else {
        $null
    }

    if ($vswhere -and (Test-Path -LiteralPath $vswhere -PathType Leaf)) {
        $installationPath = & $vswhere -latest -prerelease -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
        if ($LASTEXITCODE -eq 0 -and $installationPath) {
            $candidate = Join-Path ($installationPath | Select-Object -First 1) 'Common7\Tools\VsDevCmd.bat'
            if (Test-Path -LiteralPath $candidate -PathType Leaf) {
                return $candidate
            }
        }
    }

    $fallbackPatterns = @()
    if ($env:ProgramFiles) {
        $fallbackPatterns += Join-Path $env:ProgramFiles 'Microsoft Visual Studio\*\*\Common7\Tools\VsDevCmd.bat'
    }
    if (${env:ProgramFiles(x86)}) {
        $fallbackPatterns += Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\*\*\Common7\Tools\VsDevCmd.bat'
    }

    foreach ($pattern in $fallbackPatterns) {
        $candidate = Get-ChildItem -Path $pattern -File -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending |
            Select-Object -First 1
        if ($candidate) {
            return $candidate.FullName
        }
    }

    return $null
}

function ConvertTo-CmdArgument {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Argument
    )

    return '"' + ($Argument -replace '"', '\"') + '"'
}

function Invoke-CheckedDotNetInVsDevCmd {
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Arguments,

        [ValidateSet('amd64', 'arm64')]
        [string]$TargetArchitecture = 'amd64'
    )

    $vsDevCmd = Get-VsDevCmdPath
    if (-not $vsDevCmd) {
        throw "VsDevCmd.bat not found. Install Visual Studio Desktop development with C++ workload before publishing NativeAOT."
    }

    $comSpec = if ($env:ComSpec) { $env:ComSpec } else { 'cmd.exe' }
    $dotnetCommand = 'dotnet ' + (($Arguments | ForEach-Object { ConvertTo-CmdArgument -Argument $_ }) -join ' ')
    $command = 'call "' + $vsDevCmd + '" -arch=' + $TargetArchitecture + ' -host_arch=amd64 && ' + $dotnetCommand

    Write-Host "Using Visual Studio developer environment: $vsDevCmd"
    Write-Host "dotnet $($Arguments -join ' ')"
    & $comSpec /d /s /c $command
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet failed with exit code $LASTEXITCODE."
    }
}

function Publish-Project {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ProjectPath,

        [Parameter(Mandatory = $true)]
        [string]$OutputDir,

        [string]$RuntimeIdentifier,

        [string]$CustomTargetsPath,

        [bool]$FrameworkDependentSingleFile = $false,

        [bool]$NativeAot = $false
    )

    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null

    $arguments = @(
        'publish',
        $ProjectPath,
        '--configuration', $Configuration,
        '--output', $OutputDir,
        '--nologo'
    )

    if ($RuntimeIdentifier) {
        $arguments += @('--runtime', $RuntimeIdentifier)
    }

    if ($CustomTargetsPath) {
        $arguments += "/p:CustomAfterMicrosoftCommonTargets=$CustomTargetsPath"
    }

    if ($FrameworkDependentSingleFile) {
        $arguments += @(
            '--self-contained', 'false',
            '--framework', $TargetFramework,
            '/p:PublishSingleFile=true',
            '/p:IncludeNativeLibrariesForSelfExtract=true'
        )
    }

    if ($NativeAot) {
        $arguments += @(
            '--framework', $TargetFramework,
            '--self-contained', 'true',
            '/p:PublishAot=true',
            '/p:IlcUseEnvironmentalTools=true'
        )
        $targetArchitecture = switch ($RuntimeIdentifier) {
            'win-arm64' { 'arm64' }
            default { 'amd64' }
        }
        Invoke-CheckedDotNetInVsDevCmd -Arguments $arguments -TargetArchitecture $targetArchitecture
    } else {
        Invoke-CheckedDotNet -Arguments $arguments
    }
}

function Copy-PublishedExe {
    param(
        [Parameter(Mandatory = $true)]
        [string]$PublishDir,

        [Parameter(Mandatory = $true)]
        [string]$SourceFileName,

        [Parameter(Mandatory = $true)]
        [string]$DestinationFileName
    )

    $source = Join-Path $PublishDir $SourceFileName
    $destination = Join-Path $UnsignedStage $DestinationFileName

    Assert-FileExists -Path $source
    Copy-Item -LiteralPath $source -Destination $destination -Force
    Write-Host "Copied: $destination"
}

function Publish-ReleaseExecutables {
    $singleFilePublishTargetsPath = Join-Path $StageRoot 'ExcludeWindowsSdkAssembly.targets'
    # 已验证主程序不需要此 Windows SDK 投影程序集；仅从主程序的单文件包中排除。
    # 保持 .NET 11、framework-dependent 和本机库自解压设置不变。
    $singleFilePublishTargets = @'
<Project>
  <Target Name="ExcludeWindowsSdkAssemblyFromBundle" BeforeTargets="GenerateSingleFileBundle">
    <ItemGroup>
      <FilesToBundle Remove="@(FilesToBundle)" Condition="'%(Filename)%(Extension)' == 'Microsoft.Windows.SDK.NET.dll'" />
      <_UnexpectedWindowsSdkBundleFile Include="@(FilesToBundle)" Condition="'%(Filename)%(Extension)' == 'Microsoft.Windows.SDK.NET.dll'" />
    </ItemGroup>
    <Error Condition="'@(_UnexpectedWindowsSdkBundleFile)' != ''" Text="Microsoft.Windows.SDK.NET.dll must not be included in the single-file bundle." />
    <Message Importance="high" Text="Excluded Microsoft.Windows.SDK.NET.dll from single-file bundle." />
  </Target>
</Project>
'@
    [System.IO.File]::WriteAllText($singleFilePublishTargetsPath, $singleFilePublishTargets, [System.Text.Encoding]::UTF8)

    $mainX64PublishDir = Join-Path $StageRoot 'FFmpegFreeUI.win-x64'
    Publish-Project -ProjectPath $MainProject -OutputDir $mainX64PublishDir -RuntimeIdentifier 'win-x64' -CustomTargetsPath $singleFilePublishTargetsPath -FrameworkDependentSingleFile $true
    Copy-PublishedExe -PublishDir $mainX64PublishDir -SourceFileName 'FFmpegFreeUI.exe' -DestinationFileName 'FFmpegFreeUI.x64.exe'

    $mainArm64PublishDir = Join-Path $StageRoot 'FFmpegFreeUI.win-arm64'
    Publish-Project -ProjectPath $MainProject -OutputDir $mainArm64PublishDir -RuntimeIdentifier 'win-arm64' -CustomTargetsPath $singleFilePublishTargetsPath -FrameworkDependentSingleFile $true
    Copy-PublishedExe -PublishDir $mainArm64PublishDir -SourceFileName 'FFmpegFreeUI.exe' -DestinationFileName 'FFmpegFreeUI.arm64.exe'

    $updaterPublishDir = Join-Path $StageRoot 'Updater'
    Publish-Project -ProjectPath $UpdaterProject -OutputDir $updaterPublishDir -RuntimeIdentifier 'win-x64' -NativeAot $true
    Copy-PublishedExe -PublishDir $updaterPublishDir -SourceFileName 'Updater.exe' -DestinationFileName 'Updater.exe'
}

function Assert-SignedExe {
    param([string]$Path, [string]$Policy)

    Assert-FileExists -Path $Path
    $signature = Get-AuthenticodeSignature -LiteralPath $Path
    $certificate = $signature.SignerCertificate
    if ($null -eq $certificate -or $signature.SignatureType -ne 'Authenticode') {
        throw "No embedded Authenticode signer found for '$Path': $($signature.StatusMessage)"
    }

    if ($Policy -eq 'test-signing') {
        # Windows can report an untrusted root for this self-signed certificate.
        $expectedFingerprint = '4CF45659FB2A658FBF8FC38AAC62FFE39E76955E4ADBE8D6E356CE1DF89817DA'
        $hashAlgorithm = [System.Security.Cryptography.SHA256]::Create()
        try {
            $fingerprint = [BitConverter]::ToString($hashAlgorithm.ComputeHash($certificate.RawData)).Replace('-', '')
        } finally {
            $hashAlgorithm.Dispose()
        }
        # Windows PowerShell can expose CERT_E_UNTRUSTEDROOT as UnknownError.
        $untrustedRootMessage = [ComponentModel.Win32Exception]::new([int]0x800B0109).Message
        $isTestStatus = $signature.Status -in @('Valid', 'NotTrusted') -or
            ($signature.Status -eq 'UnknownError' -and $signature.StatusMessage -eq $untrustedRootMessage)
        if ($fingerprint -ne $expectedFingerprint -or -not $isTestStatus) {
            throw "Test signature verification failed for '$Path': $($signature.StatusMessage)"
        }
    } else {
        $signer = $certificate.GetNameInfo([System.Security.Cryptography.X509Certificates.X509NameType]::SimpleName, $false)
        if ($signature.Status -ne 'Valid' -or $signer -ne 'SignPath Foundation' -or $null -eq $signature.TimeStamperCertificate) {
            throw "Expected a valid, timestamped SignPath Foundation signature for '$Path': $($signature.StatusMessage)"
        }
    }

    Write-Host "Authenticode: $Path | $($certificate.Subject) | $($signature.Status)"
}

if ($VerifySignedPath) {
    if ($TestSign -or $SkipBuild) { throw 'Verification cannot be combined with -TestSign or -SkipBuild.' }
    Assert-SignedExe -Path $VerifySignedPath -Policy $SigningPolicy
    return
}

if ($SkipBuild -and -not $TestSign) { throw '-SkipBuild requires -TestSign.' }

if ($TestSign) {
    if ([string]::IsNullOrWhiteSpace($env:SIGNPATH_API_TOKEN)) {
        throw 'Set SIGNPATH_API_TOKEN for a SignPath test-signing submitter.'
    }
    Import-Module SignPath -MinimumVersion '4.4.6' -ErrorAction Stop
}

if ($SkipBuild) {
    foreach ($name in $AssetNames) { Assert-FileExists -Path (Join-Path $OutputDirectory $name) }
} else {
    Assert-FileExists -Path $MainProject
    Assert-FileExists -Path $UpdaterProject
    Get-Command dotnet -ErrorAction Stop | Out-Null
}

$UnsignedStage = Join-Path $StageRoot 'unsigned'
New-Item -ItemType Directory -Path $UnsignedStage -Force | Out-Null

try {
    if ($SkipBuild) {
        $UnsignedStage = $OutputDirectory
    } else {
        Publish-ReleaseExecutables
    }

    $destinationDirectory = $OutputDirectory
    $outputStage = $UnsignedStage
    if ($TestSign) {
        $outputStage = Join-Path $StageRoot 'test-signed'
        New-Item -ItemType Directory -Path $outputStage | Out-Null
        $request = @{
            OrganizationId = 'bccb9ad8-a1ed-409e-a970-197f98d05d00'
            ProjectSlug = 'FFmpegFreeUI'
            SigningPolicySlug = 'test-signing'
            ApiToken = $env:SIGNPATH_API_TOKEN
            WaitForCompletion = $true
            WaitForCompletionTimeoutInSeconds = 600
        }
        foreach ($name in $AssetNames) {
            $unsigned = Join-Path $UnsignedStage $name
            $signed = Join-Path $outputStage $name
            Write-Host "Submitting $name to SignPath test-signing ..."
            SignPath\Submit-SigningRequest @request -InputArtifactPath $unsigned -OutputArtifactPath $signed | Out-Null
            Assert-SignedExe -Path $signed -Policy 'test-signing'
        }
        $destinationDirectory = Join-Path $OutputDirectory 'test-signed'
    }

    New-Item -ItemType Directory -Path $destinationDirectory -Force | Out-Null
    foreach ($name in $AssetNames) {
        Copy-Item -LiteralPath (Join-Path $outputStage $name) -Destination (Join-Path $destinationDirectory $name) -Force
    }
} finally {
    if (Test-Path -LiteralPath $StageRoot -PathType Container) {
        Remove-Item -LiteralPath $StageRoot -Recurse -Force
    }
}

Write-Host ''
Write-Host 'Publish complete.'
Write-Host "Output directory: $destinationDirectory"
