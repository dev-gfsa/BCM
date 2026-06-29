using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.Main
{
    [Route($"api/{ApiConfig.ApiVersion}/Main/[controller]")]
    [ApiController]
    public abstract class BaseBCMMainApiController : ControllerBase
    {
    }

}
