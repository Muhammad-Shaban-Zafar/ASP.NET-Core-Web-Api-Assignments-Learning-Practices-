// File: MyWebApi.Api/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Application.DTOs.Authentication;
using MyWebApi.Application.Interfaces;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("register/student")]
    public async Task<IActionResult> RegisterStudent([FromBody] RegisterStudentDto dto)
    {
        try
        {
            await _authService.RegisterStudentAsync(dto);
            // Agar service method poora ho jaye to 200 OK return karen
            return Ok(new { message = "Student registered successfully." });
        }

        catch (Exception ex)
        {
            // Ab yahan par ex.Message se error message milega.
            // Isko Bad Request ya Internal Server Error ki surat mein return karen.
            // Aap ex.Message se check kar sakte hain ke kis tarah ka error hai.

            if (ex.Message.Contains("Registration failed"))
            {
                // Identity framework se validation error aaye to Bad Request return karen
                return BadRequest(new { error = ex.Message });
            }
            else
            {
                // Baqi tamam exceptions ke liye Internal Server Error return karen
                return StatusCode(500, new { error = "An unexpected error occurred.", details = ex.Message });
            }
        }
    }


    //[HttpPost("login")]
    //public async Task<IActionResult> Login([FromBody] LoginDto dto)
    //{
    //    var result = await _authService.LoginAsync(dto);
    //    if (!result.IsSuccess)
    //    {
    //        return Unauthorized(new { error = result.Error });
    //    }
    //    return Ok(result.Value);
    //}
}
