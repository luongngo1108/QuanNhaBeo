using Backend.Data;
using Backend.Models.DTOs;
using Backend.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Backend.Business
{
    public class AuthBusiness
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;
        private readonly SignInManager<Employee> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthBusiness(ApplicationDbContext context, UserManager<Employee> userManager, SignInManager<Employee> signInManager, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<ReturnResult<Employee>> Login(string email, string password)
        {
            var result = new ReturnResult<Employee>();
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var signInResult = await _signInManager.CheckPasswordSignInAsync(user, password, false);
                if (signInResult.Succeeded)
                {
                    result.Result = await _context.Employees
                        .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                        .FirstOrDefaultAsync(u => u.Id == user.Id);
                    return result;
                }
            }

            result.Message = "Invalid email or password!";
            return result;
        }

        public async Task<bool> SendEmailResetPassword(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                // Save to Tokens table if needed specifically
                _context.Tokens.Add(new Token
                {
                    UserId = user.Id,
                    TokenValue = token,
                    Type = "reset-password",
                    Expires = DateTime.UtcNow.AddMinutes(30)
                });
                await _context.SaveChangesAsync();
                // Send email logic would go here
                return true;
            }
            return false;
        }

        public async Task<bool> ChangePassword(Guid userId, string token, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user != null)
            {
                var resetResult = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (resetResult.Succeeded)
                {
                    var savedToken = await _context.Tokens.FirstOrDefaultAsync(t => t.UserId == userId && t.TokenValue == token);
                    if (savedToken != null)
                    {
                        _context.Tokens.Remove(savedToken);
                        await _context.SaveChangesAsync();
                    }
                    return true;
                }
            }
            return false;
        }

        public async Task<string> GenerateOTP(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var otp = new Random().Next(100000, 999999).ToString();
                _context.Tokens.Add(new Token
                {
                    UserId = user.Id,
                    TokenValue = otp,
                    Type = "mobile-otp",
                    Expires = DateTime.UtcNow.AddMinutes(5)
                });
                await _context.SaveChangesAsync();
                return otp;
            }
            return null;
        }

        public async Task<bool> ValidateOTP(string email, string otp)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var token = await _context.Tokens
                    .Where(t => t.UserId == user.Id && t.Type == "mobile-otp" && t.TokenValue == otp && t.Expires > DateTime.UtcNow)
                    .FirstOrDefaultAsync();
                return token != null;
            }
            return false;
        }

        public string GenerateJwtToken(Employee user)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);

            // Create user object for frontend
            var userRoles = user.UserRoles != null 
                ? user.UserRoles.Select(ur => (object)new { roleName = ur.Role?.Name?.ToLower() }).ToList() 
                : new List<object>();
            
            var userPayload = new
            {
                id = user.Id,
                email = user.Email,
                firstName = user.FirstName,
                lastName = user.LastName,
                roles = userRoles
            };

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim("user", System.Text.Json.JsonSerializer.Serialize(userPayload), JsonClaimValueTypes.Json)
            };

            // Add standard roles for [Authorize(Roles="...")]
            if (user.UserRoles != null)
            {
                foreach (var userRole in user.UserRoles)
                {
                    if (userRole.Role != null)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
                    }
                }
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"])),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
