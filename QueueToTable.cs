using System;
using System.Text.Json;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.WebJobs;
using QueueToTableFunction.Models;


namespace QueueToTableFunction.Functions
{
    public class QueueToTable
    {
        private readonly TableClient _tableClient;
        private readonly ILogger _logger;

        public QueueToTable(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<QueueToTable>();

            // Use connection string from environment setting
            string? connString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            string tableName = "ProductsQueueTable";

            if (!string.IsNullOrEmpty(connString))
            {
                var serviceClient = new TableServiceClient(connString);
                _tableClient = serviceClient.GetTableClient(tableName);
                _tableClient.CreateIfNotExists();
            }
            else
            {
                throw new InvalidOperationException("Storage connection string not configured.");
            }
        }

        [FunctionName("QueueToTable")]
        public async Task RunAsync([QueueTrigger("productqueue", Connection = "AzureWebJobsStorage")] string queueItem)
        {
            _logger.LogInformation($"C# Queue trigger processed: {queueItem}");

            ProductEntity? product;
            try
            {
                product = JsonSerializer.Deserialize<ProductEntity>(queueItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deserialize queue message");
                return;
            }

            if (product is null)
            {
                _logger.LogWarning("Product is null after deserialization.");
                return;
            }

            // Assign partition and row keys if not provided
            product.PartitionKey ??= "default";
            product.RowKey = string.IsNullOrEmpty(product.RowKey) ? Guid.NewGuid().ToString() : product.RowKey;

            await _tableClient.UpsertEntityAsync(product, TableUpdateMode.Replace);
            _logger.LogInformation($"Inserted/Updated entity with RowKey: {product.RowKey}");
        }
    }
}

