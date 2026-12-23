using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Constants;

namespace TodoList.Web.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected int GetUserId() => int.Parse(User.FindFirstValue(ApiConstants.CLAIM_USER_ID)!);
    }
}