using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.DTOs;

namespace TodoList.Web.Api
{
    [Authorize]
    public class AuthController(IAuthService authService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await authService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await authService.LoginAsync(request);
            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var result = await authService.GetCurrentUserAsync(GetUserId());
            return Ok(result);
        }

        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            await authService.ChangePasswordAsync(GetUserId(), request);
            return NoContent();
        }
    }
}