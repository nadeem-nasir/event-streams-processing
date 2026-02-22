# Title
Using Azure Functions Isolated Model to Process and Store Telemetry Data from Event Hubs in Cosmos DB
# Introduction 
Telemetry data is a valuable source of information for monitoring and analyzing the performance and behavior of cloud applications, IoT devices, and networking devices. 
However, processing and storing such large volumes of data can pose significant challenges in terms of scalability, latency, and cost. 
In this case study, we will demonstrate how to use Azure Functions isolated model to create serverless functions that can handle high-throughput telemetry data from Event Hubs and Cosmos DB. 
By using Azure Functions isolated model, we can achieve better isolation, security, and flexibility for our functions, while reducing the operational overhead and complexity of managing servers and infrastructure.
# Preqrequisites
- Azure subscription
- Visual Studio 2022 or later 
- .NET 8.0
- Azure Functions Core Tools v4.x
- Azure development workload in Visual Studio
- Azure Cosmos db
- Azure Event Hubs
# Azure resources used in the project
- Azure Function App in .NET 8.0, isolated worker process  Linux OS
- Azure hosting plan
- Azure Confugurations in Bicep template
- Azure Storage
- Azure Event Hubs
- Azure Cosmos DB
- Cosmos Datbase and container depployment using Bicep template
- Azure Key Vault
- Azure Application Insights
- Azure storage account role assignments in bicep template
- Bicep template deploy all the required resources and also set the required configurations. so it is easy to deploy the infrastructure and test the application
# To run the application locally
- Clone the repository
- Open the solution in Visual Studio 2022 or later
- Rename template.local.settings.json to local.settings.json
- Update the connection string in local.settings.json or in appsettings.json
- Build the solutio and wait to restore packages
# Deploying Azure Function Apps using Azure DevOps
- Azure subscription
- Deploy infrastructure using Azure Bicep temnplate from infra folder
- Create a new project in Azure DevOps or GitHub
- Create a new service connection in Azure DevOps or GitHub
- Create variables group in Azure DevOps or GitHub
- Create a new pipeline in Azure DevOps or GitHub using the pipelines.yaml file from deploy folder
- Push the code to the repository
# Learning Outcomes of the Case Study 
- Explain the benefits and challenges of processing and storing telemetry data in the cloud
- Create and configure Azure Functions isolated model to handle high-throughput data from Event Hubs and Cosmos DB
- Use Event Grid to enable low-latency event triggers and real-time outputs for your functions
- Integrate your functions with Cosmos DB, Event Hubs, and Key Vault using bindings and connection strings
- Deploy and manage your functions using infrastructure as code in Bicep and CI/CD as code
- Monitor and troubleshoot your functions using Azure Monitor and Application Insights
- Secure your functions using Azure AD and Managed Identities
- Use Azure Functions to process and store telemetry data from IoT devices, cloud applications, and networking devices 
# Various industry use cases of the case study
- Healthcare
- Manufacturing
- Retail
- Energy
# Extend the Case Study: Todo For Learning
- Deploy the infrastructure using Azure Bicep
- Update AzureWebJobsStorage,EventHubConnectionString and EventHubName in local.settings.json
- Run the function locally
- Implement @Microsoft.KeyVault reference in local.settings.json as it was done in DataImportProcessing case study
- Create a new function that use Cosmos DB output binding to store the telemetry data in Cosmos DB. Currently function is using repository pattern to store the data in Cosmos DB
- Read more about Cosmos DB output binding here: https://learn.microsoft.com/en-us/azure/azure-functions/functions-bindings-cosmosdb-v2-output?tabs=python-v2%2Cisolated-process%2Cnodejs-v4%2Cextensionv4&pivots=programming-language-csharp
