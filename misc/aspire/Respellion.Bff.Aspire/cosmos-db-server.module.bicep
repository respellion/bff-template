@description('The location for the resource(s) to be deployed.')
param location string = resourceGroup().location

resource cosmos_db_server 'Microsoft.DocumentDB/databaseAccounts@2024-08-15' = {
  name: take('cosmosdbserver-${uniqueString(resourceGroup().id)}', 44)
  location: location
  properties: {
    locations: [
      {
        locationName: location
        failoverPriority: 0
      }
    ]
    capabilities: [
      {
        name: 'EnableServerless'
      }
    ]
    consistencyPolicy: {
      defaultConsistencyLevel: 'Session'
    }
    databaseAccountOfferType: 'Standard'
    disableLocalAuth: true
  }
  kind: 'GlobalDocumentDB'
  tags: {
    'aspire-resource-name': 'cosmos-db-server'
  }
}

resource traffic_db 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-08-15' = {
  name: 'traffic-db'
  location: location
  properties: {
    resource: {
      id: 'traffic-db'
    }
  }
  parent: cosmos_db_server
}

resource entries 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-08-15' = {
  name: 'entries'
  location: location
  properties: {
    resource: {
      id: 'entries'
      partitionKey: {
        paths: [
          '/location'
        ]
        kind: 'Hash'
      }
    }
  }
  parent: traffic_db
}

output connectionString string = cosmos_db_server.properties.documentEndpoint

output name string = cosmos_db_server.name