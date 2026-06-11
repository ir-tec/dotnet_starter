using System.Text;
using GameStore.data;
using GameStore.Endpoints;
using GameStore.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// ALL service registrations go HERE (BEFORE Build)
// ==========================================

// Add your custom services
builder.Services.AddValidation();
builder.Services.AddScoped<ITokenService, TokenService>(); 
builder.Services.AddScoped<IGamesServices, GamesServices>();
builder.AddGameStoreDb();

// Add Authorization (MUST be before Build)
builder.Services.AddAuthorization();

// Add API Explorer for Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        // For development - add error details
        options.IncludeErrorDetails = true;
    });

// If you're using controllers, add this too
builder.Services.AddControllers();

// Optional: Add Swagger

// ==========================================
// Build the application
// ==========================================
var app = builder.Build();

// ==========================================
// Middleware configuration goes HERE (AFTER Build)
// ==========================================



// Order matters for these middleware
app.UseAuthentication();  // First: Authenticate users
app.UseAuthorization();   // Second: Authorize users

// Map endpoints
app.MapControllers();     // If using controllers
app.MapGamesEndpoints();
app.MapGenresEndpoints();
app.MapAuthEndpoints();

// Database migration (should be after building, before running)
app.MigrateDb();

// ==========================================
// Run the application
// ==========================================
app.Run();