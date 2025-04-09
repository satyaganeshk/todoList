//using CRUDApplication.Entity;
//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Mvc;

//namespace CRUDApplication.Controllers
//{
//    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
//    [ApiController]
//    public class TeacherController: ControllerBase
//    {
//        private static List<studententity> students = new List<studententity>();

//        [HttpGet]
//        public IActionResult GetAllStudents()
//        {
//            return Ok(students);
//        }

//        [HttpGet("{id}")]
//        public IActionResult Read(int id)
//        {
//            var student = students.FirstOrDefault(s => s.id == id);
//            return Ok(student);
//        }


//        [HttpPost]
//        public IActionResult CreateMultiple(List<studententity> studentList)
//        {
//            students.AddRange(studentList);
//            return Created(string.Empty, studentList);
//        }

//        [HttpDelete("{id}")]
//        public IActionResult Delete(int id)
//        {
//            var student = students.FirstOrDefault(s => s.id == id);
//            if (student != null)
//            {
//                students.Remove(student);
//                return Ok(student);
//            }
//            return NotFound();
//        }

//        [HttpPut("{id}")]
//        public IActionResult Update(int id, studententity updatedStudent)
//        {
//            var student = students.FirstOrDefault(s => s.id == id);
//            if (student != null)
//            {
//                student.name = updatedStudent.name;
//                student.age = updatedStudent.age;
//                student.phoneNumber = updatedStudent.phoneNumber;
//                student.email = updatedStudent.email;
//                return Ok(student);
//            }
//            return NotFound();
//        }
//    }
//}
