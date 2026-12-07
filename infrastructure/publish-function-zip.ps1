<#
.SYNOPSIS
  Envoie un zip directement a une Function App Flex Consumption (API One Deploy).
.DESCRIPTION
  Remplace 'az functionapp deployment source config-zip', inutilisable avec Azure CLI < 2.60.
  Azure CLI ne sert ici qu'a trouver l'application et a obtenir un jeton.
.EXAMPLE
  ./infrastructure/publish-function-zip.ps1 -ResourceGroup rg-tenisu -ZipPath publish/api.zip
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $ResourceGroup,
    [Parameter(Mandatory)] [string] $ZipPath,
    # Facultatif si le groupe de ressources ne contient qu'une Function App.
    [string] $FunctionAppName,
    [int] $TimeoutSeconds = 600
)

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12

function Assert-Success([string] $Step) {
    if ($LASTEXITCODE -ne 0) { throw "Echec : $Step" }
}

$zip = (Resolve-Path $ZipPath).Path

if (-not $FunctionAppName) {
    $names = @(az functionapp list --resource-group $ResourceGroup --query '[].name' --output tsv)
    Assert-Success 'recherche de la Function App'
    if ($names.Count -ne 1) { throw "$($names.Count) Function App dans $ResourceGroup : precisez -FunctionAppName." }
    $FunctionAppName = $names[0]
}

# Nom d'hote du service de deploiement (SCM) de l'application.
$scmHost = az functionapp show --resource-group $ResourceGroup --name $FunctionAppName `
    --query "hostNameSslStates[?hostType=='Repository'].name | [0]" --output tsv
Assert-Success 'lecture de la Function App'

$token = az account get-access-token --query accessToken --output tsv
Assert-Success 'obtention du jeton (az login)'
$headers = @{ Authorization = "Bearer $token" }

Write-Host "Envoi de $zip vers $FunctionAppName..."
$deploymentId = Invoke-RestMethod -Method Post -Uri "https://$scmHost/api/publish?RemoteBuild=false" `
    -Headers $headers -ContentType 'application/zip' -InFile $zip -TimeoutSec $TimeoutSeconds

# Reponse vide : le deploiement s'est termine pendant l'appel. Sinon, on suit son identifiant.
if ($deploymentId) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    do {
        Start-Sleep -Seconds 5
        $deployment = Invoke-RestMethod -Uri "https://$scmHost/api/deployments/$deploymentId" -Headers $headers

        # 4 = succes ; -1, 3, 5, 6 = annule, echec, conflit, succes partiel ; autre = en cours.
        if ($deployment.status -in -1, 3, 5, 6) {
            throw "Deploiement en echec (statut $($deployment.status)). Details : https://$scmHost/api/deployments/$deploymentId/log"
        }
        if ((Get-Date) -gt $deadline) { throw "Deploiement non termine apres $TimeoutSeconds secondes." }
    } while ($deployment.status -ne 4)
}

Write-Host "Backend deploye sur $FunctionAppName."
