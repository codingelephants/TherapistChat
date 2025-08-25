using Microsoft.AspNetCore.Mvc;

namespace TherapistChatAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuthorization]
public class ConfigController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public ConfigController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet]
    public IActionResult GetConfig()
    {
        try
        {
            var apiKeyPath = Path.Combine(_environment.ContentRootPath, "api-key.config");
            var promptPath = Path.Combine(_environment.ContentRootPath, "prompt.config");
            
            var config = new { apiKey = "", prompt = "" };
            
            // Load API key
            if (System.IO.File.Exists(apiKeyPath))
            {
                var apiKey = System.IO.File.ReadAllText(apiKeyPath).Trim();
                if (!string.IsNullOrEmpty(apiKey))
                {
                    config = new { apiKey, prompt = config.prompt };
                }
            }
            
            // Load prompt
            if (System.IO.File.Exists(promptPath))
            {
                var prompt = System.IO.File.ReadAllText(promptPath).Trim();
                if (!string.IsNullOrEmpty(prompt))
                {
                    config = new { apiKey = config.apiKey, prompt };
                }
            }
            
            if (string.IsNullOrEmpty(config.apiKey))
            {
                return NotFound(new { error = "API key configuration file not found or empty" });
            }

            return Ok(config);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Could not load configuration", details = ex.Message });
        }
    }
}
