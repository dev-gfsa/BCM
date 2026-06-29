using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.ITDRP
{
    [Route($"api/{ApiConfig.ApiVersion}/ITDRP/[controller]")]
    [ApiController]
    public abstract class BaseITDRPApiController : ControllerBase
    {

    }
}
