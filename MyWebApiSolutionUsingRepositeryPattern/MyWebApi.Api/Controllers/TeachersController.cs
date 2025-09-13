using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Application.DTOs.Students;
using MyWebApi.Application.DTOs.Teachers;
using MyWebApi.Application.Interfaces;

namespace MyWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {

        private readonly ITeacherService _service;
        public TeachersController(ITeacherService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTeacherDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return Ok(created);
            //return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }



    }
}
