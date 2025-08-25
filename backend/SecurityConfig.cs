namespace TherapistChatAPI;

public class SecurityConfig
{
    public string[] AllowedDomains { get; set; } = Array.Empty<string>();
    public string ApiKeyHeaderName { get; set; } = "X-API-Key";
    public string ApiKeyValue { get; set; } = string.Empty;
}
