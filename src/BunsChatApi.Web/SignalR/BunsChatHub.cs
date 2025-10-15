using BunsChatApi.Search.Models;
using BunsChatApi.Search.Services;
using Microsoft.AspNetCore.SignalR;

namespace BunsChatApi.Web.SignalR;

public class BunsChatHub(
    ISearchServiceProxy searchServiceProxy,
    ILogger<BunsChatHub> logger) : Hub
{
    public async Task SendMessage(string bunName, int searchParameter)
    {
        var connectionId = Context.ConnectionId;
        var requestId = Guid.NewGuid().ToString();
        
        logger.LogInformation($"Запрос от {connectionId}: {bunName}, {(SearchParameter)searchParameter}");

        try
        {
            await Clients.Caller.SendAsync("ProcessingStarted", requestId);

            object responseArgument;
            
            var response = await searchServiceProxy.SearchAsync(bunName, (SearchParameter)searchParameter, CancellationToken.None);
            if (response == null)
            {
                responseArgument = new
                {
                    ErrorMessage = "some error"
                };
            }
            else
            {
                responseArgument = new
                {
                    BunName = response.BunName,
                    Parameter = response.SearchParameter,
                    Text = response.Message
                };
            }
            
            await Clients.Caller.SendAsync("ReceiveMessage", responseArgument);

            logger.LogInformation($"Ответ отправлен для {connectionId}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Ошибка для {connectionId}");
            await Clients.Caller.SendAsync("Error", new {
                message = ex.Message,
                requestId = requestId
            });
        }
    }

    public override async Task OnConnectedAsync()
    {
        logger.LogInformation($"Клиент подключен: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation($"Клиент отключен: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }
}