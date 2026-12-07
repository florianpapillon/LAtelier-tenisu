targetScope = 'resourceGroup'

@description('Préfixe des ressources.')
@minLength(3)
@maxLength(10)
param appName string = 'tenisu'

@description('Région des ressources (doit proposer le plan Flex Consumption).')
param location string = resourceGroup().location

var suffix = uniqueString(resourceGroup().id)
var tags = { application: appName }

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring'
  params: {
    name: '${appName}-${suffix}'
    location: location
    tags: tags
  }
}

module storage 'modules/storage.bicep' = {
  name: 'storage'
  params: {
    name: take('st${appName}${suffix}', 24)
    location: location
    tags: tags
  }
}

module backend 'modules/backend.bicep' = {
  name: 'backend'
  params: {
    name: 'func-${appName}-${suffix}'
    location: location
    tags: tags
    storageAccountName: storage.outputs.name
    deploymentContainerName: storage.outputs.deploymentContainerName
    dataContainerName: storage.outputs.dataContainerName
    appInsightsConnectionString: monitoring.outputs.connectionString
  }
}

module secrets 'modules/keyvault.bicep' = {
  name: 'keyvault'
  params: {
    name: take('kv-${appName}-${suffix}', 24)
    location: location
    tags: tags
    functionAppName: backend.outputs.name
  }
}

module frontend 'modules/frontend.bicep' = {
  name: 'frontend'
  params: {
    name: 'web-${appName}-${suffix}'
    location: location
    tags: tags
    backendUrl: backend.outputs.url
    keyVaultName: secrets.outputs.vaultName
    functionKeySecretUri: secrets.outputs.functionKeySecretUri
    appInsightsConnectionString: monitoring.outputs.connectionString
  }
}

output functionAppName string = backend.outputs.name
output backendUrl string = backend.outputs.url
output webAppName string = frontend.outputs.name
output frontendUrl string = frontend.outputs.url
