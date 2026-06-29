using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers
{
    [Route("api/main/[controller]")]
    [ApiController]
    public class TestApiController : Controller
    {
        [HttpGet("GetArea")]
        public IActionResult Index()
        {
            return Ok("this is a test api result");
        }
    }
}
