using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Logix.MVC.LogixAPIs.BCM.Main
{
    [Route($"api/{ApiConfig.ApiVersion}/BCM/Main/[controller]")]
    [ApiController]
    public abstract class BaseBCMMainApiController : ControllerBase
    {
    }
}
