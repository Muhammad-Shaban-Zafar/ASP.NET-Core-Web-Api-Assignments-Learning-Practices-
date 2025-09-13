using System.Security.Claims;
using AuthenticationAndAuthorization.Data;
using AuthenticationAndAuthorization.DTOs;
using AuthenticationAndAuthorization.Models;
using AuthenticationAndAuthorization.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAndAuthorization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly ApplicationDbContext _dbContext;

        public AuthController(UserManager<ApplicationUser> userManager, JwtTokenGenerator jwtTokenGenerator, ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _dbContext = dbContext;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new ApplicationUser { UserName = model.Username, Email = model.Email, IsRealCustomer = model.IsRealCustomer };
            var result = await _userManager.CreateAsync(user, model.Password!);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            // Yahan par role assign karne ka code shamil hoga
            // Jo user register ho raha hai, usay 'User' role assign kar dein.
            await _userManager.AddToRoleAsync(user, "Customer");

            // Claims add karna
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, user.Id), 
                new System.Security.Claims.Claim(ClaimTypes.Email, user.Email), 
                new System.Security.Claims.Claim("FullName", $"{model.FirstName} {model.LastName}"),
                new System.Security.Claims.Claim("IsRealCustomer", user.IsRealCustomer.ToString())
            };
            await _userManager.AddClaimsAsync(user, claims);

            // 2. UserProfile mein data insert karna
            var userProfile = new UserProfile
            {
                UserId = user.Id, // Foreign Key ke liye user ki Id istemaal karein
                FirstName = model.FirstName,
                LastName = model.LastName,
                City = model.City
            };

            // UserProfile ko database context mein add karein
            _dbContext.UserProfiles.Add(userProfile);
            await _dbContext.SaveChangesAsync(); // Changes ko save karein
            return Ok(new { Message = "User created successfully!" });
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByNameAsync(model.Username!);
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password!))
            {
                var token = await _jwtTokenGenerator.GenerateToken(user);
                return Ok(new { Token = token });
                //return Ok("Login Successfully");
            }

            return Unauthorized(new { Message = "Invalid username or password" });
        }

    }
}
