using TodoList.Core.Entities;
using TodoList.SharedKernel.DTOs;

namespace TodoList.Core.Interfaces
{
    public interface IJwtTokenService
    {
        LoginResponse CreateToken(AppUser user);
    }
}