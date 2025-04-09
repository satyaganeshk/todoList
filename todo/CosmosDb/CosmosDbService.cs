using Microsoft.Azure.Cosmos;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using todo.Entity;

namespace todo.CosmosDb
{
    public class CosmosDbService : ICosmosDbService
    {
        private readonly Microsoft.Azure.Cosmos.Container _container;

        public CosmosDbService(CosmosClient cosmosClient, string databaseName, string containerName)
        {
            _container = cosmosClient.GetContainer(databaseName, containerName);
        }

        public async Task<TodoEntity?> GetItemAsync(string id)
        {
            try
            {
                var response = await _container.ReadItemAsync<TodoEntity>(id, new PartitionKey(id));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<IEnumerable<TodoEntity>> GetItemsAsync(string query)
        {
            var queryDefinition = new QueryDefinition(query);
            var queryResultSetIterator = _container.GetItemQueryIterator<TodoEntity>(queryDefinition);

            var results = new List<TodoEntity>();
            while (queryResultSetIterator.HasMoreResults)
            {
                var response = await queryResultSetIterator.ReadNextAsync();
                results.AddRange(response.ToList());
            }

            return results;
        }

        public async Task AddItemAsync(TodoEntity item)
        {
            await _container.CreateItemAsync(item, new PartitionKey(item.id));
        }

        public async Task UpdateItemAsync(string id, TodoEntity item)
        {
            await _container.UpsertItemAsync(item, new PartitionKey(id));
        }

        public async Task DeleteItemAsync(string id)
        {
            await _container.DeleteItemAsync<TodoEntity>(id, new PartitionKey(id));
        }

        public Task GetAllItemsAsync(string v)
        {
            throw new NotImplementedException();
        }

        public Task<TodoEntity> GetItemAsync(string id, string v)
        {
            throw new NotImplementedException();
        }

        public Task UpdateItemAsync(string id, string v, TodoEntity item)
        {
            throw new NotImplementedException();
        }

        public Task DeleteItemAsync(string id, string v)
        {
            throw new NotImplementedException();
        }
    }
}
