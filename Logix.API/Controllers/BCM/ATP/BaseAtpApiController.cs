using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.ATP
{
    [Route($"api/{ApiConfig.ApiVersion}/ATP/[controller]")]
    [ApiController]
    public abstract class BaseAtpApiController : ControllerBase
    {

    }
}
