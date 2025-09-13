using CrudUsingMediatrWithSwagger.Features.Students.Commands;
using CrudUsingMediatrWithSwagger.Features.Students.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CrudUsingMediatrWithSwagger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        // POST: api/students
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentCommand command)
        {
            if (command == null) return BadRequest("Invalid data");

            var studentId = await _mediator.Send(command);
            return Ok(new { Message = "Student Created Successfully", Id = studentId });
        }


        // GET: api/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }



        // GET: api/students/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery(id));
            if (student == null)
                return NotFound(new { Message = "Student Not Found" });

            return Ok(student);
        }


        // ✅ PUT: api/students/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentCommand command)
        {
            if (command == null || id != command.Id)
                return BadRequest("Invalid Request");

            var isUpdated = await _mediator.Send(command);

            if (!isUpdated)
                return NotFound(new { Message = "Student Not Found" });

            return Ok(new { Message = "Student Updated Successfully" });
        }



        // ✅ DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var isDeleted = await _mediator.Send(new DeleteStudentCommand(id));

            if (!isDeleted)
                return NotFound(new { Message = "Student Not Found" });

            return Ok(new { Message = "Student Deleted Successfully" });
        }


    }
}
