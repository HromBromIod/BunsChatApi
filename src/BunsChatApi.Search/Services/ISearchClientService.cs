using BunsChatApi.Search.Contracts;

namespace BunsChatApi.Search.Services;

public interface ISearchClientService : IAsyncDisposable
{
    Task<SearchBunResponse?> SearchAsync(string bunName, string? parameter, CancellationToken cancellationToken);
}