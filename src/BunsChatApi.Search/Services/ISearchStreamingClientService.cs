using BunsChatApi.Search.Contracts;

namespace BunsChatApi.Search.Services;

public interface ISearchStreamingClientService
{
    IAsyncEnumerable<SearchBunChunkResponse> SearchStreamingAsync(string bunName, string parameter, CancellationToken cancellationToken);
}