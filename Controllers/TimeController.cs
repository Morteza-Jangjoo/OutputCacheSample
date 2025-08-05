using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TimeController : ControllerBase
{
    [HttpGet("now")]
    [OutputCache(PolicyName = "TimePolicy")]
    public IActionResult GetTime([FromQuery] bool noCache = false)
    {
        if (noCache)
        {
            // When the condition is true, the cache is ignored
            // زمانی که شرط برقرار باشد، کش نادیده گرفته می‌شود
            HttpContext.Response.Headers["Cache-Control"] = "no-store";
        }

        return Ok(new { Time = DateTime.Now });
    }
}