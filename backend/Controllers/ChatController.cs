using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TherapistChatAPI.Application.Interfaces;

namespace TherapistChatAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuthorization]
public class ChatController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly IChatService _chatService;

    public ChatController(IWebHostEnvironment environment, IConfiguration configuration, HttpClient httpClient, IChatService chatService)
    {
        _environment = environment;
        _configuration = configuration;
        _httpClient = httpClient;
        _chatService = chatService;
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

            // Get or create chat and user
            var userName = request.UserName ?? "Anonymous";
            var chat = await _chatService.CreateChatAsync(userName, request.UserEmail);

            // Save only the new user message to database (the last user message in the request)
            var userMessages = request.Messages.Where(m => m.Role == "user").ToList();
            if (userMessages.Any())
            {
                var newUserMessage = userMessages.Last(); // Only save the last (newest) user message
                await _chatService.AddMessageAsync(chat.Id, newUserMessage.Role, newUserMessage.Content, request.Model, request.Temperature);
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
                // Handle streaming response and save assistant message
                var stream = await response.Content.ReadAsStreamAsync();
                
                // Create a custom stream that collects the assistant's response
                var assistantMessageCollector = new AssistantMessageCollector(stream, chat.Id, _chatService, request.Model, request.Temperature);
                var streamResult = new FileStreamResult(assistantMessageCollector, "text/event-stream");
                
                return streamResult;
            }
            else
            {
                // Handle regular response
                var responseContent = await response.Content.ReadAsStringAsync();
                var responseJson = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                // Save assistant response to database
                if (responseJson.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var firstChoice = choices[0];
                    if (firstChoice.TryGetProperty("message", out var message) && 
                        message.TryGetProperty("content", out var contentElement))
                    {
                        var assistantContent = contentElement.GetString() ?? "";
                        await _chatService.AddMessageAsync(chat.Id, "assistant", assistantContent, request.Model, request.Temperature);
                    }
                }
                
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
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
}

public class ChatMessage
{
    public string Role { get; set; } = "";
    public string Content { get; set; } = "";
}

public class AssistantMessageCollector : Stream
{
    private readonly Stream _baseStream;
    private readonly Guid _chatId;
    private readonly IChatService _chatService;
    private readonly string? _model;
    private readonly double? _temperature;
    private readonly StringBuilder _assistantContent = new();
    private bool _isComplete = false;

    public AssistantMessageCollector(Stream baseStream, Guid chatId, IChatService chatService, string? model, double? temperature)
    {
        _baseStream = baseStream;
        _chatId = chatId;
        _chatService = chatService;
        _model = model;
        _temperature = temperature;
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        var bytesRead = await _baseStream.ReadAsync(buffer, offset, count, cancellationToken);
        
        if (bytesRead > 0)
        {
            // Convert bytes to string and collect assistant content
            var chunk = Encoding.UTF8.GetString(buffer, offset, bytesRead);
            CollectAssistantContent(chunk);
        }
        else if (!_isComplete)
        {
            // Stream is complete, save the assistant message
            await SaveAssistantMessage();
            _isComplete = true;
        }

        return bytesRead;
    }

    private void CollectAssistantContent(string chunk)
    {
        // Parse Server-Sent Events format
        var lines = chunk.Split('\n');
        foreach (var line in lines)
        {
            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6).Trim();
                if (data == "[DONE]")
                {
                    continue;
                }

                try
                {
                    var json = JsonSerializer.Deserialize<JsonElement>(data);
                    if (json.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                    {
                        var firstChoice = choices[0];
                        if (firstChoice.TryGetProperty("delta", out var delta) && 
                            delta.TryGetProperty("content", out var content))
                        {
                            var contentText = content.GetString();
                            if (!string.IsNullOrEmpty(contentText))
                            {
                                _assistantContent.Append(contentText);
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore parsing errors for malformed chunks
                }
            }
        }
    }

    private async Task SaveAssistantMessage()
    {
        if (_assistantContent.Length > 0)
        {
            try
            {
                await _chatService.AddMessageAsync(_chatId, "assistant", _assistantContent.ToString(), _model, _temperature);
            }
            catch
            {
                // Log error but don't fail the stream
            }
        }
    }

    // Implement other required Stream methods
    public override bool CanRead => _baseStream.CanRead;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => _baseStream.Length;
    public override long Position { get => _baseStream.Position; set => throw new NotSupportedException(); }
    public override void Flush() => _baseStream.Flush();
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
