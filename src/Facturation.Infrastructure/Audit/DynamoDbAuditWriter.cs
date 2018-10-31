using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;

namespace Facturation.Infrastructure.Audit
{
    public class DynamoDbAuditWriter : IAuditWriter, IAwsInitializable
    {
        private readonly IAmazonDynamoDB _dynamoDb;
        private readonly string _tableName;

        public DynamoDbAuditWriter(IAmazonDynamoDB dynamoDb, string tableName)
        {
            _dynamoDb = dynamoDb ?? throw new ArgumentNullException(nameof(dynamoDb));
            _tableName = string.IsNullOrEmpty(tableName) ? throw new ArgumentNullException(nameof(tableName)) : tableName;
        }

        public async Task InitializeAsync()
        {
            ListTablesResponse tables = await _dynamoDb.ListTablesAsync().ConfigureAwait(false);
            if (!tables.TableNames.Contains(_tableName))
            {
                await _dynamoDb.CreateTableAsync(new CreateTableRequest
                {
                    TableName = _tableName,
                    AttributeDefinitions = new List<AttributeDefinition>
                    {
                        new AttributeDefinition("id", ScalarAttributeType.S),
                        new AttributeDefinition("timestamp", ScalarAttributeType.S)
                    },
                    KeySchema = new List<KeySchemaElement>
                    {
                        new KeySchemaElement("id", KeyType.HASH),
                        new KeySchemaElement("timestamp", KeyType.RANGE)
                    },
                    ProvisionedThroughput = new ProvisionedThroughput(1, 1)
                }).ConfigureAwait(false);
            }
        }

        public Task WriteAsync(string category, object payload)
        {
            if (string.IsNullOrEmpty(category))
            {
                throw new ArgumentNullException(nameof(category));
            }

            string json = payload == null ? "{}" : JsonConvert.SerializeObject(payload);

            var item = new Dictionary<string, AttributeValue>
            {
                ["id"] = new AttributeValue { S = Guid.NewGuid().ToString("N") },
                ["category"] = new AttributeValue { S = category },
                ["timestamp"] = new AttributeValue { S = DateTime.UtcNow.ToString("o") },
                ["payload"] = new AttributeValue { S = json }
            };

            return _dynamoDb.PutItemAsync(_tableName, item);
        }
    }
}
