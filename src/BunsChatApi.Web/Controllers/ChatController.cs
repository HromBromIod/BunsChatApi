using System.ComponentModel.DataAnnotations;
using BunsChatApi.Search.Services;
using BunsChatApi.Web.Contarcts;
using Microsoft.AspNetCore.Mvc;

namespace BunsChatApi.Web.Controllers;

[ApiController]
[Route("api/v1/chat")]
public class ChatController(
    ISearchClientService searchClientService) : ControllerBase
{
    [HttpGet("bun/{bunName}")]
    public async Task<ActionResult> SearchBun(
        [FromRoute(Name = "bunName"), Required] string bunName,
        [FromQuery(Name = "searchParameter")] string? parameter,
        CancellationToken cancellationToken)
    {
        var result = await searchClientService.SearchAsync(bunName, parameter, cancellationToken);
        if (result == null)
            return BadRequest();
        
        var response = new ChatResponse
        {
            BunName = result.BunName,
            SearchParameter = result.SearchParameter,
            MessageText = result.MessageText
        };
        return Ok(response);
    }
}