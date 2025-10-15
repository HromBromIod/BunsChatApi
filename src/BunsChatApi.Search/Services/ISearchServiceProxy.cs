using BunsChatApi.Search.Contracts;
using BunsChatApi.Search.Models;

namespace BunsChatApi.Search.Services;

public interface ISearchServiceProxy
{
    Task<SearchResponse?> SearchAsync(string bunName, SearchParameter parameter, CancellationToken cancellationToken);
}