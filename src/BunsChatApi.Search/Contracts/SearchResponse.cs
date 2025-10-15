using System.Text.Json.Serialization;

namespace BunsChatApi.Search.Contracts;

public class SearchResponse
{
    [JsonPropertyName("bun_name")]
    public required string BunName { get; set; }
    [JsonPropertyName("search_parameter")]
    public required string SearchParameter { get; set; }
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}