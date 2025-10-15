using BunsChatApi.Core.Settings;
using BunsChatApi.Search.Services;
using BunsChatApi.Search.Services.Implementation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BunsChatApi.Search;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSearchProxy(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.Configure<SearchApiSettings>(configuration.GetRequiredSection(nameof(SearchApiSettings)));

        serviceCollection.AddHttpClient<ISearchServiceProxy, SearchServiceProxy>();
        
        return serviceCollection;
    }
}