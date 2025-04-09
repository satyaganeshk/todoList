using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using System.Text.Json;

namespace StudentLibraryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly Container _container;

        public StudentController(CosmosClient cosmosClient)
        {
            var database = cosmosClient.GetDatabase("LibraryDatabase");
            _container = database.GetContainer("LibraryContainer");
        }

        [HttpPost("CreateMultiple")]
        public async Task<IActionResult> CreateMultiple([FromBody] List<StudentEntity> studentList)
        {
            if (studentList == null || !studentList.Any())
                return BadRequest("Student list is empty.");

            var tasks = new List<Task>();

            foreach (var student in studentList)
            {
                // Assign Id and UId if not already set
                student.Id = string.IsNullOrWhiteSpace(student.Id) ? Guid.NewGuid().ToString() : student.Id;
                student.UId = string.IsNullOrWhiteSpace(student.UId) ? Guid.NewGuid().ToString() : student.UId;
                student.DocumentType = "student";

                // Optional logging
                Console.WriteLine("Creating student: " + JsonSerializer.Serialize(student));

                // Create item in Cosmos DB
                tasks.Add(_container.CreateItemAsync(student, new PartitionKey("student")));
            }

            await Task.WhenAll(tasks);

            return Created(string.Empty, studentList);
        }

        [HttpGet("AvailableStudents")]
        public async Task<IActionResult> GetStudents()
        {
            var query = "SELECT * FROM c WHERE c.dtype = 'student'";
            var queryDefinition = new QueryDefinition(query);
            var students = new List<StudentEntity>();

            using var iterator = _container.GetItemQueryIterator<StudentEntity>(queryDefinition);

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                students.AddRange(response);
            }

            return Ok(students);
        }
    }
}
