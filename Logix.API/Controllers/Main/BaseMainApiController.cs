using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.Main
{
    [Route($"api/{ApiConfig.ApiVersion}/Main/[controller]")]
    [ApiController]
    public abstract class BaseMainApiController : ControllerBase
    {
        //[HttpGet("Test")]
        //public IActionResult Test()
        //{
        //    return Ok("this is BaseMainApi index");
        //}
    }
}
