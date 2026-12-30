using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Constants;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.DTOs;

namespace TodoList.Web.Api
{
    [Authorize(Roles = ApiConstants.ROLE_ADMIN)]
    public class AdminController(IAdminService adminService) : BaseApiController
    {
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] UserQuery query)
        {
            var result = await adminService.GetUsersAsync(query);
            return Ok(result);
        }

        [HttpPut("users/{id:int}/lock")]
        public async Task<IActionResult> SetLock(int id, LockUserRequest request)
        {
            var result = await adminService.SetLockAsync(GetUserId(), id, request);
            return Ok(result);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var result = await adminService.GetStatsAsync();
            return Ok(result);
        }
    }
}