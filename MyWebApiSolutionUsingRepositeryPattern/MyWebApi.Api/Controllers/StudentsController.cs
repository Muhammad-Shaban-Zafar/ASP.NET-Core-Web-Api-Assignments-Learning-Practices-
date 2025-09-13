using Microsoft.AspNetCore.Mvc;
using MyWebApi.Application.DTOs;
using MyWebApi.Application.DTOs.Students;
using MyWebApi.Application.Interfaces;
using System.Threading.Tasks;

namespace MyWebApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {

        private readonly IStudentService _service;
        public StudentsController(IStudentService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return Ok(created);
            //return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    var students = await _service.GetAllAsync();
        //    return Ok(students);
        //}



        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetById(int id)
        //{
        //    var student = await _service.GetByIdAsync(id);
        //    if (student == null) return NotFound();     // 404 if not found
        //    return Ok(student);                          // 200 + DTO if found
        //}



        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto dto)
        //{
        //    if (!ModelState.IsValid) return BadRequest(ModelState);

        //    var updated = await _service.UpdateAsync(id, dto);
        //    if (updated == null) return NotFound();

        //    return Ok(updated);   // 200 OK + updated DTO
        //}



        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var deleted = await _service.DeleteAsync(id);
        //    if (!deleted) return NotFound();  // 404 if not found

        //    return NoContent();               // 204 No Content on successful delete
        //}


    }
}
