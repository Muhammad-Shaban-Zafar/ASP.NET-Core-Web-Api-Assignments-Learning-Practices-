using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Application.DTOs.Classes;
using MyWebApi.Application.DTOs.Teachers;
using MyWebApi.Application.Interfaces;

namespace MyWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {

        private readonly IClassService _service;
        public ClassesController(IClassService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClassCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return Ok(created);
            //return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

    }
}
