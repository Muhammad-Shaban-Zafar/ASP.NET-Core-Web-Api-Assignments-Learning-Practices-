using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Application.DTOs.Classes;
using MyWebApi.Application.DTOs.Courses;
using MyWebApi.Application.Interfaces;

namespace MyWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {


        private readonly ICoursesService _service;
        public CoursesController(ICoursesService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return Ok(created);
            //return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }



    }
}
