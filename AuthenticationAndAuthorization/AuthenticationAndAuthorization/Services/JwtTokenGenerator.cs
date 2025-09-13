using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using AuthenticationAndAuthorization.Models; // Ensure this is correct

namespace AuthenticationAndAuthorization.Services
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager;

        public JwtTokenGenerator(IConfiguration configuration, UserManager<ApplicationUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        public async Task<string> GenerateToken(ApplicationUser user)
        {
            // JWT mein shamil kiye jane wale claims
            var claims = new List<Claim> 

            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id), // Subject (user id)
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // JWT ID
                new Claim(ClaimTypes.Name, user.UserName!) // User ka username
            };

            // 1. Database se user ke custom claims fetch karen
            var customClaims = await _userManager.GetClaimsAsync(user);

            // 2. Custom claims ko claims list mein add karen
            claims.AddRange(customClaims);

            // 3. User ke roles ko claims mein shamil karen
            var userRoles = await _userManager.GetRolesAsync(user);
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // JWT ki secret key lena
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // JWT token ki details
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims, // Ab claims list mein custom claims shamil hain
                expires: DateTime.Now.AddHours(2), // Token ki expiration time (maslan, 2 ghante)
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
