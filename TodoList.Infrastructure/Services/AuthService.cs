using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoList.Core.Constants;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.SharedKernel;
using TodoList.SharedKernel.DTOs;
using TodoList.SharedKernel.Exceptions;

namespace TodoList.Infrastructure.Services
{
    public class AuthService(
        AppDbContext dbContext,
        IPasswordHasher<AppUser> passwordHasher,
        IJwtTokenService jwtTokenService) : IAuthService
    {
        public async Task<UserInfoResponse> RegisterAsync(RegisterRequest request)
        {
            var email = NormalizeEmail(request.Email);

            var exists = await dbContext.Users
                .AnyAsync(u => u.Email == email)
                .ConfigureAwait(false);
            if (exists)
            {
                throw new AppException(409, "EMAIL_ALREADY_EXISTS", "Email is already registered.");
            }

            var user = new AppUser
            {
                Email = email,
                FullName = request.FullName.Trim(),
                Role = ApiConstants.ROLE_USER,
                CreateId = ApiConstants.SYSTEM_USER,
                UpdateId = ApiConstants.SYSTEM_USER
            };
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

            dbContext.Users.Add(user);
            try
            {
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
            catch (DbUpdateException)
            {
                throw new AppException(409, "EMAIL_ALREADY_EXISTS", "Email is already registered.");
            }

            return ToUserInfo(user);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var email = NormalizeEmail(request.Email);

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG)
                .ConfigureAwait(false);

            if (user == null || !IsPasswordValid(user, request.Password))
            {
                throw new AppException(401, "INVALID_CREDENTIALS", "Invalid email or password.");
            }

            if (user.IsLocked)
            {
                throw new AppException(403, "ACCOUNT_LOCKED", "Account is locked.");
            }

            return jwtTokenService.CreateToken(user);
        }

        public async Task<UserInfoResponse> GetCurrentUserAsync(int userId)
        {
            var user = await GetActiveUserAsync(userId).ConfigureAwait(false);
            return ToUserInfo(user);
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
        {
            var user = await GetActiveUserAsync(userId).ConfigureAwait(false);

            if (!IsPasswordValid(user, request.OldPassword))
            {
                throw new AppException(400, "INVALID_OLD_PASSWORD", "Old password is incorrect.");
            }

            user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
            user.UpdateId = userId.ToString();
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }

        private async Task<AppUser> GetActiveUserAsync(int userId)
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG)
                .ConfigureAwait(false);

            return user ?? throw new AppException(404, "USER_NOT_FOUND", "User not found.");
        }

        private bool IsPasswordValid(AppUser user, string password) =>
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;

        private static UserInfoResponse ToUserInfo(AppUser user)
        {
            var response = new UserInfoResponse();
            PropertyCopier<AppUser, UserInfoResponse>.Copy(user, response);
            return response;
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    }
}