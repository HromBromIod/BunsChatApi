using Microsoft.AspNetCore.Mvc;

namespace BunsChatApi.Web.Controllers;

[ApiController]
[Route("api/v1/chat")]
public class ChatController() : ControllerBase
{
    [HttpGet("bun/{bunName}")]
    public async Task<ActionResult> GetModels()
    {
        return Ok();
    }
}