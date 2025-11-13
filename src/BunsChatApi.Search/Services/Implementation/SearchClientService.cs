using System.Runtime.CompilerServices;
using System.Threading.Channels;
using BunsChatApi.Core.Settings;
using BunsChatApi.Search.Contracts;
using BunsChatApi.Search.Models;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BunsChatApi.Search.Services.Implementation;

internal class SearchClientService : ISearchClientService
{
    private readonly HubConnection _connection;
    private readonly IOptions<SearchHubSettings> _searchHubOptions;
    private readonly ILogger<SearchClientService> _logger;

    public SearchClientService(
        IOptions<SearchHubSettings> searchHubOptions,
        ILogger<SearchClientService> logger)
    {
        _searchHubOptions = searchHubOptions;
        _logger = logger;
        _connection = InitializeConnection();
    }
    
    public async Task<SearchBunResponse?> SearchAsync(string bunName, string? parameter, CancellationToken cancellationToken)
    {
        var methodName = parameter switch
        {
            SearchParameters.History => _searchHubOptions.Value.BunHistory,
            SearchParameters.Story => _searchHubOptions.Value.BunStory,
            SearchParameters.Recipe => _searchHubOptions.Value.BunRecipe,
            _ => default
        };

        if (methodName == null)
            return null;

        var isConnected = await ConnectAsync(cancellationToken);
        if (!isConnected)
            return null;

        var request = new SearchBunRequest
        {
            RequestId = Guid.NewGuid().ToString(),
            BunName = bunName,
            SearchType = string.Empty
        };
        return await _connection.InvokeAsync<SearchBunResponse>(methodName, request, cancellationToken);
    }
    
    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
    
    private HubConnection InitializeConnection()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(_searchHubOptions.Value.Url)
            .WithAutomaticReconnect()
            .ConfigureLogging(opt => opt.SetMinimumLevel(LogLevel.Information))
            .Build();
        
        connection.Closed += exception =>
        {
            if (exception != null) _logger.LogError(exception.Message);
            return Task.CompletedTask;
        };
        connection.Reconnected += message =>
        {
            if (message != null) _logger.LogInformation(message);
            return Task.CompletedTask;
        };
        connection.Reconnecting += exception =>
        {
            if (exception != null) _logger.LogError(exception.Message);
            return Task.CompletedTask;
        };

        return connection;
    }
    
    private async Task<bool> ConnectAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (_connection.State == HubConnectionState.Connected)
                return true;

            await _connection.StartAsync(cancellationToken);
            
            _logger.LogInformation("Connected to SearchHub. Connection ID: {ConnectionId}", _connection.ConnectionId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to SearchHub at {HubUrl}", _searchHubOptions.Value.Url);
            return false;
        }
    }
}