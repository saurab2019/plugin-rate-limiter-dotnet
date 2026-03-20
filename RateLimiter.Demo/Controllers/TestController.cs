using Microsoft.AspNetCore.Mvc;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;


namespace RateLimiter.Demo.Controllers
{
    [ApiController]
    [Route("api/test")]

    public class TestController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new
            {
                message = "Request successful"
            });
        }
    }
}
