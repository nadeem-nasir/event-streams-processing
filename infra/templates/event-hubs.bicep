@description('The location to deploy the Event Hub Namespace to')
param location string

@description('name for your hub. This name must be globally unique, with a length between 3 and 50 alphanumeric characters. The name can also include the dash - character.')
param eventHubsName string

@description('The name of our event hub that we will provision as part of this namespace')
param eventHubsNamespaceName string

@allowed([
  'Basic'
  'Standard'
])
@description('The SKU that we will provision this Event Hubs Namespace to.')
param eventHubsSkuName string



resource eventHub 'Microsoft.EventHub/namespaces@2021-11-01' = {
  name: eventHubsName
  location: location
  sku: {
    name: eventHubsSkuName
    tier: eventHubsSkuName
    capacity: 1
  }
  properties: {
    isAutoInflateEnabled: false
    maximumThroughputUnits: 0
  }
  identity: {
    type: 'SystemAssigned'
  }
}

resource eventHubNamespace 'Microsoft.EventHub/namespaces/eventhubs@2021-11-01' = {
  name: eventHubsNamespaceName
  parent: eventHub
  properties: {
    messageRetentionInDays: 1
    partitionCount: 1
  }
}

output eventHubNamespaceName string = eventHubNamespace.name
output eventHubNamespaceId string = eventHubNamespace.id
output eventHubName string = eventHub.name
