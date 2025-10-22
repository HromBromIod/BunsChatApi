using BunsChatApi.Core.Settings;
using BunsChatApi.Search.Services;
using BunsChatApi.Search.Services.Implementation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BunsChatApi.Search;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSearch(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.Configure<SearchHubSettings>(configuration.GetRequiredSection(nameof(SearchHubSettings)));

        serviceCollection.AddSingleton<ISearchClientService, SearchClientService>();
        
        return serviceCollection;
    }
}