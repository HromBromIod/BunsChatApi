using System.Text.Json.Serialization;

namespace BunsChatApi.Search.Contracts;

public class SearchBunChunkResponse
{
    [JsonPropertyName("bun_name")]
    public required string BunName { get; set; }
    [JsonPropertyName("message_text_chunk")]
    public string? MessageTextChunk { get; set; }
    [JsonPropertyName("is_completed")]
    public required bool IsCompleted { get; set; }
    [JsonPropertyName("metadata")]
    public Metadata? Metadata { get; set; }
}