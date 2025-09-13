using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands;
using CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudUsingInterfaceAndServicesWithMediatr.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<GetStudentByIdQuery> _getByIdValidator;
        private readonly IValidator<DeleteStudentCommand> _deleteValidator;

        public StudentsController(
            IMediator mediator,
            IValidator<GetStudentByIdQuery> getByIdValidator,
            IValidator<DeleteStudentCommand> deleteValidator)
        {
            _mediator = mediator;
            _getByIdValidator = getByIdValidator;
            _deleteValidator = deleteValidator;
        }


        [HttpPost]
        public async Task<ActionResult<Result<Student>>> CreateStudent([FromBody] CreateStudentCommand command)
        {   
            if (command == null)
                return BadRequest(Result<string>.Failure("Invalid data"));

            var result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
         


        [HttpGet]
        public async Task<ActionResult<Result<IEnumerable<Student>>>> GetAllStudents()
        {
            var result = await _mediator.Send(new GetAllStudentsQuery());
            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<Result<Student>>> GetStudentById(int id)
        {
            // ✅ Step 1: Id se query object bna lo
            var query = new GetStudentByIdQuery(id);

            // ✅ Step 2: Validator se manually validate kara lo
            await _getByIdValidator.ValidateAndThrowAsync(query);


            // ✅ Step 3: Mediator handler call karo
            var result = await _mediator.Send(query);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }



        [HttpPut("{id}")]
        public async Task<ActionResult<Result<Student>>> UpdateStudent(int id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id)
                return BadRequest(Result<string>.Failure("Id mismatch"));

            var result = await _mediator.Send(command);
            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<string>>> DeleteStudent(int id)
        {
            var command = new DeleteStudentCommand(id);

            // Manual validation
            await _deleteValidator.ValidateAndThrowAsync(command);


            var result = await _mediator.Send(command);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);

        }


    }
}
