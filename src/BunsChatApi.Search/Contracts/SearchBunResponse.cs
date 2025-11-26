using System.Text.Json.Serialization;

namespace BunsChatApi.Search.Contracts;

public class SearchBunResponse
{
    [JsonPropertyName("bun_name")]
    public required string BunName { get; set; }
    [JsonPropertyName("search_parameter")]
    public required string SearchParameter { get; set; }
    [JsonPropertyName("message_text")]
    public string? MessageText { get; set; }    
    [JsonPropertyName("metadata")]
    public Metadata? Metadata { get; set; }
}