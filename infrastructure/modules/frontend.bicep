param name string
param location string
param tags object
param backendUrl string
param keyVaultName string
param functionKeySecretUri string
param appInsightsConnectionString string

var keyVaultSecretsUserRoleId = '4633458b-17de-408a-b874-0445c86b69e6'

resource vault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: keyVaultName
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: 'plan-${name}'
  location: location
  tags: tags
  kind: 'linux'
  // Offre gratuite : 60 minutes CPU par jour, pas d'Always On, connexions WebSocket limitées.
  sku: { name: 'F1', tier: 'Free' }
  properties: { reserved: true }
}

resource webApp 'Microsoft.Web/sites@2024-04-01' = {
  name: name
  location: location
  tags: tags
  kind: 'app,linux'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    // Blazor Server : le navigateur doit rester sur la même instance.
    clientAffinityEnabled: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      webSocketsEnabled: true
      alwaysOn: false
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
    }
  }
}

resource secretAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(vault.id, webApp.id, keyVaultSecretsUserRoleId)
  scope: vault
  properties: {
    principalId: webApp.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', keyVaultSecretsUserRoleId)
  }
}

resource appSettings 'Microsoft.Web/sites/config@2024-04-01' = {
  parent: webApp
  name: 'appsettings'
  properties: {
    Backend__BaseUrl: backendUrl
    Backend__FunctionKey: '@Microsoft.KeyVault(SecretUri=${functionKeySecretUri})'
    APPLICATIONINSIGHTS_CONNECTION_STRING: appInsightsConnectionString
  }
  dependsOn: [secretAccess]
}

output name string = webApp.name
output url string = 'https://${webApp.properties.defaultHostName}'
