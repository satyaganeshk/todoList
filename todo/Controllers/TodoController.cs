using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using todo.Models;
using todo.DTO;

namespace todo.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        public string URI = "https://localhost:8081";
        public string PrimaryKey = "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==";
        public string DatabaseName = "todo";
        public string ContainerName = "todo";

        private readonly Container container;

        public TodoController()
        {
            container = GetContainer();
        }

        [HttpPost]
        public async Task<IActionResult> AddTodo([FromBody] TodoDTO todoDTO)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(todoDTO.id))
                    return BadRequest("id is required.");

                var todo = new TodoModel
                {
                    id = todoDTO.id,
                    Title = todoDTO.Title,
                    IsCompleted = todoDTO.IsCompleted,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    dType = "todo"
                };

                await container.CreateItemAsync(todo, new PartitionKey("todo"));
                return Ok(todo);
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return Conflict("A todo with this id already exists.");
            }
            catch (Exception ex)
            {
                return BadRequest("Failed to add todo: " + ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTodo(string id, string title, bool isCompleted)
        {
            var existingTodo = container.GetItemLinqQueryable<TodoModel>(true)
                .Where(t => t.dType == "todo" && t.id == id)
                .AsEnumerable()
                .FirstOrDefault();

            if (existingTodo != null)
            {
                existingTodo.Title = title;
                existingTodo.IsCompleted = isCompleted;
                existingTodo.UpdatedAt = DateTime.UtcNow;

                try
                {
                    var response = await container.UpsertItemAsync(existingTodo, new PartitionKey("todo"));
                    return Ok("Todo updated successfully");
                }
                catch (Exception ex)
                {
                    return BadRequest("Update failed: " + ex.Message);
                }
            }

            return NotFound("Todo not found.");
        }

        [HttpGet]
        public IActionResult GetTodoById(string id)
        {
            try
            {
                var todo = container.GetItemLinqQueryable<TodoModel>(true)
                    .Where(t => t.dType == "todo" && t.id == id)
                    .AsEnumerable()
                    .FirstOrDefault();

                if (todo == null)
                    return NotFound("Todo not found.");

                return Ok(todo);
            }
            catch
            {
                return BadRequest("Error while fetching todo.");
            }
        }


        [HttpGet]
        public IActionResult GetAllTodos()
        {
            try
            {
                var todos = container.GetItemLinqQueryable<TodoModel>(true)
                    .Where(t => t.dType == "todo")
                    .AsEnumerable()
                    .ToList();

                return Ok(todos);
            }
            catch
            {
                return BadRequest("Failed to fetch todos.");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTodo(string id)
        {
            try
            {
                await container.DeleteItemAsync<TodoModel>(id, new PartitionKey("todo"));
                return Ok("Todo deleted successfully.");
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound("Todo not found.");
            }
            catch (Exception ex)
            {
                return BadRequest("Error deleting todo: " + ex.Message);
            }
        }

        private Container GetContainer()
        {
            CosmosClient client = new CosmosClient(URI, PrimaryKey);
            Database database = client.GetDatabase(DatabaseName);
            return database.GetContainer(ContainerName);
        }
    }
}
