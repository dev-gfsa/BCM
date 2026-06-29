using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Risk
{
    [Route($"api/{ApiConfig.ApiVersion}/Risk/[controller]")]
    [ApiController]
    public abstract class BaseRiskApiController : ControllerBase
    {

    }
}
