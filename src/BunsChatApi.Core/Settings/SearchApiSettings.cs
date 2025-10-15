namespace BunsChatApi.Core.Settings;

public class SearchApiSettings
{
    public required string Url { get; init; }
    public required string BunHistory { get; init; }
    public required string BunStory { get; init; }
    public required string BunRecipe { get; init; }
}