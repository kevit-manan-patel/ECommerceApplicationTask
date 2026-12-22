using Microsoft.AspNetCore.Mvc;

namespace ECommerceApplicationTask.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("error")]
        public Task<IActionResult> GenerateError()
        {
            throw new Exception("This is man made error");
        }

        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }


        [HttpGet("success")]
        public IActionResult Success()
        {
            _logger.LogInformation("API called successfully");
            return Ok("API SUCCESS");
        }


    }
}
    