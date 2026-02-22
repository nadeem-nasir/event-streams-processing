
@description('Location to deploy the resources')
param location string = resourceGroup().location

@description('Prefix for the environment name when creating the resources in this deployment.')
param environmentNamePrefix string

@description('Prefix for the name of the application, workload, or service that the resource is a part of.')
param ProjectOrApplicationNamePrefix string = 'showcase'

@description('Prefix for the name of the application instance.')
param ProjectOrApplicationInstanceNamePrefix string = '01'

@description('The object ID of the user or service principal that will be granted access to the key vault.')
param KeyVaultAdministratorObjectId string = ''

@description('Runtime for the function worker.')
@allowed([
  'dotnet'
  'node'
  'python'
  'java'
  'dotnet-isolated'
])
param functionWorkerRuntime string 

@description('Name of the function app.')
param FunctionAppName string

@description('Specifies the operating system used for the Azure Function hosting plan.')
@allowed([
  'Windows'
  'Linux'
])
param functionPlanOS string


var applicationRegionPrefix = substring(location, 0, 2)

var resourceNameSuffix = '${environmentNamePrefix}-${applicationRegionPrefix}-${ProjectOrApplicationInstanceNamePrefix}'

var hostingPlanName = 'asp-${ProjectOrApplicationNamePrefix}-${resourceNameSuffix}'

var storageAccountNamePrefix = 'st-${ProjectOrApplicationNamePrefix}-${resourceNameSuffix}'

var storageAccountFullName = toLower(replace(storageAccountNamePrefix, '-', ''))

var storageAccountName = length(storageAccountFullName) > 23 ? substring(storageAccountFullName,0,23) : storageAccountFullName

var isReserved = ((functionPlanOS == 'Linux') ? true : false)

var functionAppkind = (isReserved ? 'functionapp,linux' : 'functionapp')


var functionAppName = 'func-${ProjectOrApplicationNamePrefix}-${FunctionAppName}-${resourceNameSuffix}'

var keyVaultName = 'kv-${ProjectOrApplicationNamePrefix}-vault-${resourceNameSuffix}'

var keyVaultResopurceName = length(keyVaultName) > 24 ? substring(keyVaultName,0,24) : keyVaultName


module keyVault './templates/key-vault.bicep'={
  name:keyVaultResopurceName
  params:{
    keyVaultName:keyVaultResopurceName
    location:location
    skuName:'standard'
    enabledForDeployment:true
    enabledForDiskEncryption:false
    enabledForTemplateDeployment:true
    tenantId:subscription().tenantId
    objectId:KeyVaultAdministratorObjectId 
    roleName:'Key Vault Administrator'
    principalType:'User'
    secretName:'demo-secret-name'
    secretValue:'demo secret value'
  }
}


resource kv 'Microsoft.KeyVault/vaults@2022-07-01' existing = {
  name: keyVaultResopurceName
  scope: resourceGroup(subscription().subscriptionId, resourceGroup().name )
}


module storageAccountResource './templates/storage-account.bicep' ={
  name: storageAccountName
  params: { 
  storageAccountName:storageAccountName
  storageAccountType:'Standard_LRS'
  location:location
  }
}


module HostingPlan './templates/hosting-plan.bicep' ={
  name: hostingPlanName
  params: { 
    location:location
    hostingPlanName:hostingPlanName
    isReserved:isReserved
  }
  dependsOn: [
    storageAccountResource
  ]
}

var cosmosDbAccountName = 'cossql-${ProjectOrApplicationNamePrefix}-device-db-account-${resourceNameSuffix}' 
var databaseName = 'cosmos-${ProjectOrApplicationNamePrefix}-device-db-${resourceNameSuffix}' 

module cosmosD './templates/cosmos-db.bicep'={
name:cosmosDbAccountName
params:{
  location:location
  cosmosDbAccountName:cosmosDbAccountName
  databaseName:databaseName
  containerName:'device-telemetry-stream-data'
  containerThroughput:400
}
}

resource cosmosDbAccount_Existing 'Microsoft.DocumentDB/databaseAccounts@2022-08-15' existing =  {
  name: cosmosDbAccountName
}

var eventHubsName = 'evh-${ProjectOrApplicationNamePrefix}-device-telemetry-stream-${resourceNameSuffix}' 
var eventHubsNamespaceName = 'evhns-${ProjectOrApplicationNamePrefix}-device-telemetry-stream-${resourceNameSuffix}' 

module eventHub './templates/event-hubs.bicep'={
name:eventHubsName
params:{
  location:location
  eventHubsName:eventHubsName
  eventHubsNamespaceName:eventHubsNamespaceName
  eventHubsSkuName:'Basic'
}
}

resource eventHub_Existing_Rule 'Microsoft.EventHub/namespaces/authorizationRules@2022-01-01-preview' existing = {
  name: '${eventHubsName}/RootManageSharedAccessKey'
}


module FunctionAppEventStreamsProcessing './templates/function-app.bicep'={
  name: functionAppName
  params: {
    functionAppName:functionAppName
    hostingPlanId:HostingPlan.outputs.hostingPlanId
    storageAccountName:storageAccountResource.name
    functionWorkerRuntime:functionWorkerRuntime
    location:location
    netFrameworkVersion:'8.0'
    linuxFxVersion:'DOTNET-ISOLATED|8.0'
    kind:functionAppkind
    keyVaultName:keyVaultResopurceName
    applicationInsightsInstrumentationKey:'8f0c7426-8512-41c5-8d84-2270e70a6d9b'
    additionalAppSettings:{
      CosmosDBConnectionString:cosmosDbAccount_Existing.listConnectionStrings().connectionStrings[0].connectionString
      CosmosDBAccountEndpoint:cosmosDbAccount_Existing.properties.documentEndpoint
      EventHubConnectionString:eventHub_Existing_Rule.listkeys().primaryConnectionString
      EventHubName:eventHubsName
    }  
   }
   dependsOn: [
    HostingPlan
    storageAccountResource
    eventHub
    eventHub_Existing_Rule
  ]
}




