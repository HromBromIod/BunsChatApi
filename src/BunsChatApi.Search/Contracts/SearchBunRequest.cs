using System.Text.Json.Serialization;

namespace BunsChatApi.Search.Contracts;

public class SearchBunRequest
{
    [JsonPropertyName("bun_name")]
    public required string BunName { get; set; }
}