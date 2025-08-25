using Microsoft.AspNetCore.Cors;
using TherapistChatAPI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add HttpClient for OpenAI API calls
builder.Services.AddHttpClient();

// Bind security configuration
var securityConfig = builder.Configuration.GetSection("Security").Get<SecurityConfig>();
builder.Services.Configure<SecurityConfig>(builder.Configuration.GetSection("Security"));

// Configure CORS with allowed domains from configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            var allowedDomains = securityConfig?.AllowedDomains ?? new[] { "http://localhost:5173" };
            policy.WithOrigins(allowedDomains)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();

// Serve React app for all other routes
app.MapFallbackToFile("index.html");

app.Run();
