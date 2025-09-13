// File: MyWebApi.Application/Services/AuthService.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using MyWebApi.Application.DTOs.Authentication;
using MyWebApi.Application.Interfaces;
using MyWebApi.Common;
using MyWebApi.Domain;
//using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
//using Microsoft.IdentityModel.Tokens;


public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStudentRepository _studentRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        IStudentRepository studentRepository,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _studentRepository = studentRepository;
        _configuration = configuration;
    }


    public async Task RegisterStudentAsync(RegisterStudentDto registerDto)
    {

        // Pehle hi check kar len, taake beja database calls se bacha ja sake
        if (await _studentRepository.ExistsByEmailAsync(registerDto.Email) ||
            await _userManager.FindByEmailAsync(registerDto.Email) != null)
            throw new Exception("Email already used.");

        if (await _studentRepository.ExistsByRollNumberAsync(registerDto.RollNumber))
            throw new Exception("Roll number already used.");

        // Database transaction shuru karen
        // Database transaction shuru karen
        using (var transaction = await _studentRepository.BeginTransactionAsync())
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = registerDto.Email,
                    Email = registerDto.Email,
                    FullName = $"{registerDto.FirstName} {registerDto.LastName}"
                };
                var identityResult = await _userManager.CreateAsync(user, registerDto.Password);
                if (!identityResult.Succeeded)
                {
                    // Agar Identity creation fail ho to exception throw karen
                    await transaction.RollbackAsync();
                    var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                    throw new Exception($"Registration failed: {errors}");
                }

                // Student record banayen aur link karen
                var student = new Student
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Gender = registerDto.Gender,
                    Email = registerDto.Email,
                    RollNumber = registerDto.RollNumber,
                    UserId = user.Id, // One-to-One link
                    IsActive = registerDto.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                await _studentRepository.AddAsync(student);


                // Optional: Courses assign karen
                if (registerDto.CourseIds != null && registerDto.CourseIds.Any())
                {
                    await _studentRepository.AssignCoursesAsync(student.StudentId, registerDto.CourseIds);
                }


                // Save changes aur transaction commit karen
                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();


                // Success ki surat mein yahan se method successfully return ho jayega.
                // Koi value return karne ki zaroorat nahi.
            }
            catch (Exception)
            {
                // Agar koi bhi exception aati hai, to transaction ko rollback karen.
                await transaction.RollbackAsync();
                // Exception ko dobara throw kar den, taaki controller use catch kar sake.
                throw;
            }
        }
    }


    //public async Task<AuthenticationResponseDto> LoginAsync(LoginDto loginDto)
    //{
    //    var user = await _userManager.FindByEmailAsync(loginDto.Email);
    //    if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
    //    {
    //        //return Result<AuthenticationResponseDto>.Failure("Invalid login credentials.");
    //    }

    //    var token = GenerateJwtToken(user);
    //    //return Result<AuthenticationResponseDto>.Success(new AuthenticationResponseDto
    //    {
    //        Token = token,
    //        FullName = user.FullName,
    //        Email = user.Email
    //    });
    //}


    //private string GenerateJwtToken(ApplicationUser user)
    //{
    //    var claims = new List<Claim>
    //    {
    //        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
    //        new Claim(JwtRegisteredClaimNames.Email, user.Email),
    //    };

    //    // Optional: User roles bhi claims mein add karen
    //    var userRoles = await _userManager.GetRolesAsync(user);
    //    foreach (var userRole in userRoles)
    //    {
    //        claims.Add(new Claim(ClaimTypes.Role, userRole));
    //    }

    //    var jwtSettings = _configuration.GetSection("JwtSettings");
    //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
    //    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    //    var token = new JwtSecurityToken(
    //        issuer: jwtSettings["Issuer"],
    //        audience: jwtSettings["Audience"],
    //        claims: claims,
    //        expires: DateTime.UtcNow.AddMinutes(30),
    //        signingCredentials: credentials);

    //    return new JwtSecurityTokenHandler().WriteToken(token);
    //}
}
