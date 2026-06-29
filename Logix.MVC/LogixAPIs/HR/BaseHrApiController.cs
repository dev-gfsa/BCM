using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    [Route($"api/{ApiConfig.ApiVersion}/HR/[controller]")]
    [ApiController]
    public class BaseHrApiController : ControllerBase
    {
        //[HttpGet("Test")]
        //public IActionResult Test()
        //{
        //    return Ok("this is BaseHRApi index");
        //}
    }
}
