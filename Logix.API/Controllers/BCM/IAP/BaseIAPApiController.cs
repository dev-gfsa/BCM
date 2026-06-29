using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.IAP
{
    [Route($"api/{ApiConfig.ApiVersion}/IAP/[controller]")]
    [ApiController]
    public abstract class BaseIAPApiController : ControllerBase
    {

    }
}
