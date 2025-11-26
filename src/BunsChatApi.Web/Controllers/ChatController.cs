using System.ComponentModel.DataAnnotations;
using System.Text;
using BunsChatApi.Search.Services;
using BunsChatApi.Web.Contarcts;
using Microsoft.AspNetCore.Mvc;

namespace BunsChatApi.Web.Controllers;

[ApiController]
[Route("api/v1/chat")]
public class ChatController(
    ISearchClientService searchClientService,
    ISearchStreamingClientService searchStreamingClientService) : ControllerBase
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
            MessageText = result.MessageText,
            Metadata = result.Metadata
        };
        return Ok(response);
    }

    [HttpGet("bun/{bunName}/streaming")]
    public async Task<IActionResult> SearchBunStreaming(
        [FromRoute(Name = "bunName"), Required] string bunName,
        [FromQuery(Name = "searchParameter")] string parameter,
        CancellationToken cancellationToken)
    {
        var resultText = new StringBuilder();

        var metadataSet = new HashSet<(string? machine_name, int? process_id)>();
        await foreach (var chunk in searchStreamingClientService.SearchStreamingAsync(bunName, parameter, cancellationToken))
        {
            resultText.Append(chunk.MessageTextChunk);
            metadataSet.Add((chunk.Metadata?.MachineName, chunk.Metadata?.ProcessId));
        }
        
        return Ok(new
        {
            response = resultText.ToString(),
            metadata = metadataSet.Select(meta => new { meta.machine_name, meta.process_id }).ToList()
        });
    }
}