using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoList.Core.Constants;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.Infrastructure.Services;
using TodoList.SharedKernel.Models;
using TodoList.Web.Middleware;
using TodoList.Web.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                x => x.Key,
                x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ErrorResponse
        {
            Code = "VALIDATION_ERROR",
            Message = "Invalid data.",
            Errors = errors
        });
    };
});
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");

        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = ApiConstants.CLAIM_USER_ID,
            RoleClaimType = ApiConstants.CLAIM_ROLE
        };
        options.Events = new JwtBearerEvents
{
    OnTokenValidated = async context =>
    {
        var userIdValue = context.Principal?.FindFirst(ApiConstants.CLAIM_USER_ID)?.Value;
        if (!int.TryParse(userIdValue, out var userId))
        {
            context.Fail("INVALID_TOKEN");
            return;
        }

        var dbContext = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG)
            .Select(u => new { u.IsLocked })
            .FirstOrDefaultAsync();

        if (user == null)
        {
            context.Fail("INVALID_TOKEN");
        }
        else if (user.IsLocked)
        {
            context.Fail("ACCOUNT_LOCKED");
        }
    },
    OnChallenge = async context =>
    {
        context.HandleResponse();

        var locked = context.AuthenticateFailure?.Message == "ACCOUNT_LOCKED";
        await ErrorResponseWriter.WriteAsync(context.HttpContext, 401,
            locked ? "ACCOUNT_LOCKED" : "UNAUTHORIZED",
            locked ? "Your account is locked." : "You are not logged in or the token is invalid.");
    },
    OnForbidden = context => ErrorResponseWriter.WriteAsync(context.HttpContext, 403, "FORBIDDEN",
        "You do not have permission to access this resource.")
};
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TodoList API v1");
        options.EnablePersistAuthorization();
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();