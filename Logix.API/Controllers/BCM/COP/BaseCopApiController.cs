using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.COP
{
    [Route($"api/{ApiConfig.ApiVersion}/COP/[controller]")]
    [ApiController]
    public abstract class BaseCopApiController : ControllerBase
    {

    }
}
