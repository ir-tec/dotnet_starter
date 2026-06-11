// Endpoints/AuthEndpoints.cs
using System.Security.Claims;
using GameStore.data;
using GameStore.DTOs;
using GameStore.Helpers;
using GameStore.models;
using GameStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth");
        
        // POST: /api/auth/register - Create new account
        group.MapPost("/register", Register);
        
        // POST: /api/auth/login - Login and get token
        group.MapPost("/login", Login);
        
        // GET: /api/auth/me - Get current user info (requires auth)
        group.MapGet("/me", GetCurrentUser).RequireAuthorization();
    }
    
    private static async Task<IResult> Register(
        RegisterDto request,
        GameStoreContext dbContext)
    { 
        
        // Check if user exists
        var existingUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email || u.Username == request.Username);
            
        if (existingUser is not null)
        {
            return Results.BadRequest(new { Error = "User with this email or username already exists" });
        }
        
        // Create new user
        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Role = "User", // Default role
            CreatedAt = DateTime.UtcNow
        };
        
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        
        return Results.Ok(new { Message = "User registered successfully" });
    }
    
    private static async Task<IResult> Login(
        LoginDto request,
        GameStoreContext dbContext,
        ITokenService tokenService)
    {
        // Find user by email or username
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.UsernameOrEmail 
                                   || u.Username == request.UsernameOrEmail);
        
        if (user is null)
        {
            return Results.Unauthorized();
        }
        
        // Verify password
        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Results.Unauthorized();
        }
        
        // Generate JWT token
        var token = tokenService.GenerateToken(user);
        
        // Calculate expiry from configuration
        var expiryMinutes = 60; // You can get this from config
        
        return Results.Ok(new AuthResponseDto(
            Token: token,
            Username: user.Username,
            Email: user.Email,
            Role: user.Role,
            ExpiresAt: DateTime.UtcNow.AddMinutes(expiryMinutes)
        ));
    }
    
    private static async Task<IResult> GetCurrentUser(
        ClaimsPrincipal user, // Injected automatically from auth
        GameStoreContext dbContext)
    {
        // Get user ID from the token
        var userIdClaim = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim is null)
        {
            return Results.Unauthorized();
        }
        
        var userId = int.Parse(userIdClaim.Value);
        var appUser = await dbContext.Users.FindAsync(userId);
        
        if (appUser is null)
        {
            return Results.NotFound();
        }
        
        return Results.Ok(new
        {
            appUser.Id,
            appUser.Username,
            appUser.Email,
            appUser.Role
        });
    }
}