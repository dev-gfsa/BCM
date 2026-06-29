using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.FRP
{
    [Route($"api/{ApiConfig.ApiVersion}/FRP/[controller]")]
    [ApiController]
    public abstract class BaseFrpApiController : ControllerBase
    {

    }
}
