using System.Runtime.CompilerServices;
using System.Threading.Channels;
using BunsChatApi.Core.Settings;
using BunsChatApi.Search.Contracts;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BunsChatApi.Search.Services.Implementation;

public class SearchStreamingClientService : ISearchStreamingClientService
{
    private readonly HubConnection _connection;
    private readonly IOptions<SearchStreamingHubSettings> _searchStreamingHubOptions;
    private readonly ILogger<SearchStreamingClientService> _logger;
    
    public SearchStreamingClientService(
        IOptions<SearchStreamingHubSettings> searchStreamingHubOptions,
        ILogger<SearchStreamingClientService> logger)
    {
        _searchStreamingHubOptions = searchStreamingHubOptions;
        _logger = logger;
        _connection = InitializeConnection();
    }
    
    public async IAsyncEnumerable<SearchBunChunkResponse> SearchStreamingAsync(string bunName, string parameter, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var isConnected = await ConnectAsync(cancellationToken);
        if (!isConnected)
            throw new InvalidOperationException("Invalid connection to SearchHub");
        
        var channel = Channel.CreateUnbounded<SearchBunChunkResponse>();
        
        _connection.On<SearchBunChunkResponse>("ReceiveChunk", async (chunk) =>
        {
            await channel.Writer.WriteAsync(chunk, cancellationToken);
            if (chunk.IsCompleted)
                channel.Writer.Complete();
        });
        
        _connection.On<string, string>("StreamError", (requestId, error) =>
        {
            _logger.LogError("Stream error for {RequestId}: {Error}", requestId, error);
            channel.Writer.Complete();
            return Task.CompletedTask;
        });

        var request = new SearchBunRequest
        {
            RequestId = Guid.NewGuid().ToString(),
            BunName = bunName,
            SearchType = parameter
        };
        await _connection.SendAsync(_searchStreamingHubOptions.Value.SearchStreaming, request, cancellationToken);

        var chunkCounter = 0;
        await foreach (var chunk in channel.Reader.ReadAllAsync(cancellationToken))
        {
            chunkCounter += 1;
            _logger.LogInformation("Current chunks count {ChunksCount} received for request: {RequestId}", chunkCounter, request.RequestId);
            yield return chunk;
            if (chunk.IsCompleted) yield break;
        }
    }
    
    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
    
    private HubConnection InitializeConnection()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(_searchStreamingHubOptions.Value.Url)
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
            
            _logger.LogInformation("Connected to SearchStreamingHub. Connection ID: {ConnectionId}", _connection.ConnectionId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to SearchStreamingHub at {HubUrl}", _searchStreamingHubOptions.Value.Url);
            return false;
        }
    }
}