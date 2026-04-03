using Backend.Business;
using Backend.Models.DTOs;
using Backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthBusiness _authBusiness;

        public AuthController(AuthBusiness authBusiness)
        {
            _authBusiness = authBusiness;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            var result = await _authBusiness.Login(model.Email, model.Password);
            if (result.Result != null)
            {
                var token = _authBusiness.GenerateJwtToken(result.Result);
                return Ok(new { accessToken = token });
            }
            return Unauthorized(result.Message);
        }

        [HttpPost("send-reset-password")]
        public async Task<IActionResult> SendResetPassword([FromBody] ResetPasswordRequestDTO model)
        {
            var success = await _authBusiness.SendEmailResetPassword(model.Email);
            return Ok(new ReturnResult { Result = "The password change request has been sent to your email." });
        }
    }

    public class LoginDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class ResetPasswordRequestDTO
    {
        public string Email { get; set; }
    }
}
