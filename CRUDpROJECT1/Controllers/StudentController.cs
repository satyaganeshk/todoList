using Microsoft.AspNetCore.Mvc;
using CosmosCrudDemo.Services;
using CosmosCrudDemo.Models;

namespace CosmosCrudDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetStudentsAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var student = await _service.GetStudentAsync(id);
            return student is null ? NotFound() : Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            await _service.AddStudentAsync(student);
            return CreatedAtAction(nameof(Get), new { id = student.id }, student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Student student)
        {
            var existing = await _service.GetStudentAsync(id);
            if (existing is null) return NotFound();

            student.id = id;
            await _service.UpdateStudentAsync(student);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetStudentAsync(id);
            if (existing is null) return NotFound();

            await _service.DeleteStudentAsync(id);
            return NoContent();
        }
    }
}

