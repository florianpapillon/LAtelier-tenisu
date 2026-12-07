param name string
param location string
param tags object
param functionAppName string

resource functionApp 'Microsoft.Web/sites@2024-04-01' existing = {
  name: functionAppName
}

resource vault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    tenantId: subscription().tenantId
    sku: { family: 'A', name: 'standard' }
    enableRbacAuthorization: true
  }
}

// La clé Function est copiée dans le coffre : elle n'apparaît ni dans le code ni dans les paramètres.
resource functionKey 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: vault
  name: 'backend-function-key'
  properties: {
    value: listKeys('${functionApp.id}/host/default', '2024-04-01').functionKeys.default
  }
}

output vaultName string = vault.name
output functionKeySecretUri string = functionKey.properties.secretUri
