[CmdletBinding(DefaultParameterSetName="Inspect")]
param(
    [Parameter(Mandatory,ParameterSetName="Inspect")][string]$VI,
    [Parameter(Mandatory,ParameterSetName="Demo")][switch]$Demo
)
$ErrorActionPreference = "Stop"
if (![Environment]::Is64BitProcess) { throw "Use 64-bit Windows PowerShell." }
$source = ""
if ($PSCmdlet.ParameterSetName -eq "Inspect") {
    $source = (Get-Item -LiteralPath $VI -ErrorAction Stop).FullName
    if ([IO.Path]::GetExtension($source) -ne ".vi") { throw "Expected a .vi file" }
    $hash = [IO.File]::ReadAllBytes($source)
} elseif (!$Demo) { throw "Select -Demo to generate the example." }
$run = (Get-Date -Format "yyyyMMdd-HHmmss-fff")
$folder = (New-Item -ItemType Directory -Path "$PSScriptRoot\..\artifacts\$run").FullName
Add-Type -Path @("$PSScriptRoot\Interop.cs","$PSScriptRoot\Workflow.cs")
$result = [LabWorkflow]::Execute($source, $folder)
if ($source -and ![Linq.Enumerable]::SequenceEqual($hash,[IO.File]::ReadAllBytes($source))) {
    throw "Input changed during inspection"
}
foreach ($name in "view.html","viewp.png","viewd.png") {
    if (!(Test-Path -LiteralPath "$folder\$name") -or (Get-Item "$folder\$name").Length -eq 0) {
        throw "Missing export: $name"
    }
}
$result | Set-Content "$folder\result.txt" -Encoding UTF8
$result
$folder
