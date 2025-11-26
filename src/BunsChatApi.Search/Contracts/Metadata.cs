using System.Text.Json.Serialization;

namespace BunsChatApi.Search.Contracts;

public class Metadata
{
    [JsonPropertyName("machine_name")]
    public string? MachineName { get; set; }
    [JsonPropertyName("process_id")]
    public int? ProcessId { get; set; }
    [JsonPropertyName("timestamp")]
    public DateTime? Timestamp { get; set; }
}