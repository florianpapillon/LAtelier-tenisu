<#
.SYNOPSIS
  Deploie l'infrastructure puis le backend et le frontend sur Azure.
.EXAMPLE
  az login
  ./infrastructure/deploy.ps1 -ResourceGroup rg-tenisu
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $ResourceGroup,
    [string] $Location = 'francecentral'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$publish = Join-Path $root 'publish'

function Assert-Success([string] $Step) {
    if ($LASTEXITCODE -ne 0) { throw "Echec : $Step" }
}

# Les entrees du zip doivent utiliser '/' : les hotes Azure sont sous Linux.
function New-DeploymentZip([string] $Source, [string] $Destination) {
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    if (Test-Path $Destination) { Remove-Item $Destination }
    $base = (Get-Item $Source).FullName.TrimEnd('\', '/')
    $zip = [System.IO.Compression.ZipFile]::Open($Destination, 'Create')
    try {
        Get-ChildItem $base -Recurse -File -Force | ForEach-Object {
            $entry = $_.FullName.Substring($base.Length + 1).Replace('\', '/')
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $_.FullName, $entry) | Out-Null
        }
    }
    finally { $zip.Dispose() }
}

# Un groupe existant est conserve tel quel (region, etiquettes) ; -Location ne sert qu'a sa creation.
$groupExists = az group exists --name $ResourceGroup
Assert-Success 'recherche du groupe de ressources'
if ($groupExists -ne 'true') {
    az group create --name $ResourceGroup --location $Location --output none
    Assert-Success 'creation du groupe de ressources'
}

$json = az deployment group create --resource-group $ResourceGroup `
    --parameters (Join-Path $PSScriptRoot 'main.bicepparam') `
    --query properties.outputs --output json
Assert-Success 'deploiement Bicep'
$outputs = $json | ConvertFrom-Json

if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
dotnet publish (Join-Path $root 'backend/Tenisu.Api') -c Release -o (Join-Path $publish 'api')
Assert-Success 'publication du backend'
dotnet publish (Join-Path $root 'frontend/Tenisu.Web') -c Release -o (Join-Path $publish 'web')
Assert-Success 'publication du frontend'

New-DeploymentZip (Join-Path $publish 'api') (Join-Path $publish 'api.zip')
New-DeploymentZip (Join-Path $publish 'web') (Join-Path $publish 'web.zip')

# Envoi direct du zip : 'config-zip' echoue sur Flex Consumption avec Azure CLI < 2.60.
& (Join-Path $PSScriptRoot 'publish-function-zip.ps1') -ResourceGroup $ResourceGroup `
    -FunctionAppName $outputs.functionAppName.value -ZipPath (Join-Path $publish 'api.zip')

az webapp deploy --resource-group $ResourceGroup --name $outputs.webAppName.value `
    --src-path (Join-Path $publish 'web.zip') --type zip --output none
Assert-Success 'deploiement du frontend'

# Force la relecture de la reference Key Vault une fois le role propage.
az webapp restart --resource-group $ResourceGroup --name $outputs.webAppName.value
Assert-Success 'redemarrage du frontend'

Write-Host "API      : $($outputs.backendUrl.value)/api"
Write-Host "Frontend : $($outputs.frontendUrl.value)"
