using Microsoft.AspNetCore.Cors;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TherapistChatAPI;
using TherapistChatAPI.Infrastructure.Data;
using TherapistChatAPI.Infrastructure.Repositories;
using TherapistChatAPI.Application.Services;
using TherapistChatAPI.Application.Interfaces;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// Add HttpClient for OpenAI API calls
builder.Services.AddHttpClient();

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add repositories
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// Add services
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<DatabaseInitializationService>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"] ?? "your-super-secret-jwt-key-that-should-be-at-least-32-characters-long";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Bind security configuration
var securityConfig = builder.Configuration.GetSection("Security").Get<SecurityConfig>();
builder.Services.Configure<SecurityConfig>(builder.Configuration.GetSection("Security"));

// Configure CORS with allowed domains from configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            // Get allowed domains from configuration
            var allowedDomainsSection = builder.Configuration.GetSection("Security:AllowedDomains");
            var allowedDomains = allowedDomainsSection.Get<string[]>() ?? new[] { 
                "http://localhost:5173", 
                "https://psycho.codingelephants.com", 
                "https://chat.psychology-tips.com", 
                "http://chat.psychology-tips.com" 
            };
            
            policy.WithOrigins(allowedDomains)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Add this if you're sending cookies/auth headers
        });
});

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var dbInitService = scope.ServiceProvider.GetRequiredService<DatabaseInitializationService>();
    await dbInitService.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Serve React app for all other routes
app.MapFallbackToFile("index.html");

app.Run();
