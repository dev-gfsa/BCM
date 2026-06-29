using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.Framework
{
    [Route($"api/{ApiConfig.ApiVersion}/Framework/[controller]")]
    [ApiController]
    public abstract class BaseBCMFrameworkApiController : ControllerBase //Framework
    {
    }
}
