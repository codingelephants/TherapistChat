using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace TherapistChatAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuthorization]
public class ChatController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public ChatController(IWebHostEnvironment environment, IConfiguration configuration, HttpClient httpClient)
    {
        _environment = environment;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    [HttpPost("completions")]
    public async Task<IActionResult> ChatCompletions([FromBody] ChatRequest request)
    {
        try
        {
            // Load API key from config file
            var apiKeyPath = Path.Combine(_environment.ContentRootPath, "api-key.config");
            if (!System.IO.File.Exists(apiKeyPath))
            {
                return NotFound(new { error = "API key configuration file not found" });
            }

            var apiKey = System.IO.File.ReadAllText(apiKeyPath).Trim();
            if (string.IsNullOrEmpty(apiKey))
            {
                return NotFound(new { error = "API key is not configured" });
            }

            // Prepare the request to OpenAI with proper JSON serialization options
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var openAiRequest = new
            {
                model = request.Model ?? "gpt-4o-mini",
                messages = request.Messages.Select(m => new { role = m.Role, content = m.Content }),
                stream = request.Stream ?? false,
                temperature = request.Temperature ?? 0.7,
                top_p = request.TopP ?? 1,
                presence_penalty = request.PresencePenalty ?? 0,
                frequency_penalty = request.FrequencyPenalty ?? 0
            };

            var json = JsonSerializer.Serialize(openAiRequest, jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Set up headers
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            // Make request to OpenAI
            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { error = $"OpenAI API error: {errorContent}" });
            }

            if (request.Stream == true)
            {
                // Handle streaming response
                var stream = await response.Content.ReadAsStreamAsync();
                return new FileStreamResult(stream, "text/event-stream");
            }
            else
            {
                // Handle regular response
                var responseContent = await response.Content.ReadAsStringAsync();
                return Content(responseContent, "application/json");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    [HttpPost("transcriptions")]
    public async Task<IActionResult> TranscribeAudio(IFormFile file, [FromForm] string model = "whisper-1")
    {
        try
        {
            // Load API key from config file
            var apiKeyPath = Path.Combine(_environment.ContentRootPath, "api-key.config");
            if (!System.IO.File.Exists(apiKeyPath))
            {
                return NotFound(new { error = "API key configuration file not found" });
            }

            var apiKey = System.IO.File.ReadAllText(apiKeyPath).Trim();
            if (string.IsNullOrEmpty(apiKey))
            {
                return NotFound(new { error = "API key is not configured" });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No audio file provided" });
            }

            // Prepare multipart form data
            using var formData = new MultipartFormDataContent();
            using var fileStream = file.OpenReadStream();
            formData.Add(new StreamContent(fileStream), "file", file.FileName);
            formData.Add(new StringContent(model), "model");

            // Set up headers
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            // Make request to OpenAI
            var response = await _httpClient.PostAsync("https://api.openai.com/v1/audio/transcriptions", formData);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { error = $"OpenAI API error: {errorContent}" });
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return Content(responseContent, "application/json");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }
}

public class ChatRequest
{
    public string? Model { get; set; }
    public List<ChatMessage> Messages { get; set; } = new();
    public bool? Stream { get; set; }
    public double? Temperature { get; set; }
    public double? TopP { get; set; }
    public double? PresencePenalty { get; set; }
    public double? FrequencyPenalty { get; set; }
}

public class ChatMessage
{
    public string Role { get; set; } = "";
    public string Content { get; set; } = "";
}
