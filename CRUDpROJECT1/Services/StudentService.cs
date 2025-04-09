using Microsoft.Azure.Cosmos;
using CosmosCrudDemo.Models;

namespace CosmosCrudDemo.Services
{
    public class StudentService
    {
        private readonly Container _container;

        public StudentService(CosmosClient dbClient)
        {
            var database = dbClient.GetDatabase("LibraryDB");
            _container = database.GetContainer("LibraryContainer");
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            var query = _container.GetItemQueryIterator<Student>("SELECT * FROM c WHERE c.dtype = 'student'");
            var results = new List<Student>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }
            return results;
        }

        public async Task<Student> GetStudentAsync(string id)
        {
            try
            {
                return await _container.ReadItemAsync<Student>(id, new PartitionKey("student"));
            }
            catch
            {
                return null;
            }
        }

        public async Task AddStudentAsync(Student student)
        {
            student.id = Guid.NewGuid().ToString();
            await _container.CreateItemAsync(student, new PartitionKey("student"));
        }

        public async Task UpdateStudentAsync(Student student)
        {
            await _container.UpsertItemAsync(student, new PartitionKey("student"));
        }

        public async Task DeleteStudentAsync(string id)
        {
            await _container.DeleteItemAsync<Student>(id, new PartitionKey("student"));
        }
    }
}
