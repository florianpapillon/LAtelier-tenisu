param name string
param location string
param tags object

resource storage 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: name
  location: location
  tags: tags
  kind: 'StorageV2'
  sku: { name: 'Standard_LRS' }
  properties: {
    minimumTlsVersion: 'TLS1_2'
    supportsHttpsTrafficOnly: true
    allowBlobPublicAccess: false
    // Accès par identité managée uniquement : aucune clé de compte n'est utilisée.
    allowSharedKeyAccess: false
  }

  resource blobService 'blobServices' = {
    name: 'default'
    properties: {
      deleteRetentionPolicy: { enabled: true, days: 7 }
    }

    resource deployments 'containers' = {
      name: 'deployments'
    }

    resource data 'containers' = {
      name: 'tennis-data'
    }
  }
}

output name string = storage.name
output deploymentContainerName string = storage::blobService::deployments.name
output dataContainerName string = storage::blobService::data.name
