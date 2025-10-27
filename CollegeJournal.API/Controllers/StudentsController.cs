using Microsoft.AspNetCore.Mvc;
using CollegeJournal.API.Models;
using CollegeJournal.API.Services;

namespace CollegeJournal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            var students = await _studentService.GetStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(Guid id)
        {
            var student = await _studentService.GetStudentAsync(id);
            return student == null ? NotFound() : Ok(student);
        }

        [HttpGet("group/{group}")]
        public async Task<ActionResult<List<Student>>> GetStudentsByGroup(string group)
        {
            var students = await _studentService.GetStudentsByGroupAsync(group);
            return Ok(students);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            var created = await _studentService.CreateStudentAsync(student);
            return CreatedAtAction(nameof(GetStudent), new { id = created.Id }, created);
        }
    }
}