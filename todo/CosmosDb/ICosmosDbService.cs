
using todo.Entity;

namespace todo.CosmosDb
{
    public interface ICosmosDbService
    {
        Task<TodoEntity> GetItemAsync(string id, string v);
        Task<IEnumerable<TodoEntity>> GetItemsAsync(string query);
        Task AddItemAsync(TodoEntity item);
        Task UpdateItemAsync(string id, string v, TodoEntity item);
        Task DeleteItemAsync(string id, string v);
        Task GetAllItemsAsync(string v);
        // Removed the incorrectly added method signature
        // Task GetAllItemsAsync(string v);
    }
}
