using System.Text.Json.Serialization;

namespace BunsChatApi.Web.Contarcts;

public class ChatResponse
{
    [JsonPropertyName("bun_name")]
    public required string BunName { get; set; }
    [JsonPropertyName("search_parameter")]
    public string? SearchParameter { get; set; }
    [JsonPropertyName("message_text")]
    public string? MessageText { get; set; }
    [JsonPropertyName("metadata")]
    public object? Metadata { get; set; }
}