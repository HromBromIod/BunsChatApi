using System.Text.Json;
using BunsChatApi.Core.Settings;
using BunsChatApi.Search.Contracts;
using BunsChatApi.Search.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BunsChatApi.Search.Services.Implementation;

internal class SearchServiceProxy(
    HttpClient httpClient,
    IOptions<SearchApiSettings> searchApiOptions,
    ILogger<SearchServiceProxy> logger) : ISearchServiceProxy
{
    public async Task<SearchResponse?> SearchAsync(string bunName, SearchParameter parameter, CancellationToken cancellationToken)
    {
        var response = parameter switch
        {
            SearchParameter.History => await InternalSearchHistoryAsync(bunName, cancellationToken),
            SearchParameter.Story => await InternalSearchStoryAsync(bunName, cancellationToken),
            SearchParameter.Recipe => await InternalSearchRecipeAsync(bunName, cancellationToken),
            _ => default
        };

        if (response == null)
        {
            logger.LogWarning("SearchServiceProxy get response error");
        }

        return response;
    }
    
    private async Task<SearchResponse?> InternalSearchHistoryAsync(string bunName, CancellationToken cancellationToken)
    {
        var baseAddress = searchApiOptions.Value.Url;
        var method = string.Format(searchApiOptions.Value.BunHistory, bunName);

        return await InternalSearchAsync($"{baseAddress}/{method}", cancellationToken);
    }
    
    private async Task<SearchResponse?> InternalSearchStoryAsync(string bunName, CancellationToken cancellationToken)
    {
        var baseAddress = searchApiOptions.Value.Url;
        var method = string.Format(searchApiOptions.Value.BunStory, bunName); 

        return await InternalSearchAsync($"{baseAddress}/{method}", cancellationToken);
    }
    
    private async Task<SearchResponse?> InternalSearchRecipeAsync(string bunName, CancellationToken cancellationToken)
    {
        var baseAddress = searchApiOptions.Value.Url;
        var method = string.Format(searchApiOptions.Value.BunRecipe, bunName);

        return await InternalSearchAsync($"{baseAddress}/{method}", cancellationToken);
    }

    private async Task<SearchResponse?> InternalSearchAsync(string requestUri, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(requestUri, cancellationToken);
        
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        var searchResponse = JsonSerializer.Deserialize<SearchResponse>(responseJson);

        return searchResponse;
    }
}