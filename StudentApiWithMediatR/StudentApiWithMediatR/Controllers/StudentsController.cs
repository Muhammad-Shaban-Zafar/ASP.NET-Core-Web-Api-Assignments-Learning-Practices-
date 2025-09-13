using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentApiWithMediatR.Application.Students.Commands;
using StudentApiWithMediatR.Application.Students.Queries;
using StudentApiWithMediatR.Models;
using System.Threading.Tasks;

namespace StudentApiWithMediatR.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentCommand command)
        {
            var student = await _mediator.Send(command);
            return Ok(student);
        }
            

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery(id));
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch");

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent(); // HTTP 204 No Content on successful update
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var command = new DeleteStudentCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();  // 204 status code for successful delete
        }

    }
}
