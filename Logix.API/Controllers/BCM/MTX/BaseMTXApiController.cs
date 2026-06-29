using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.MTX
{
    [Route($"api/{ApiConfig.ApiVersion}/MTX/[controller]")]
    [ApiController]
    public abstract class BaseMTXApiController : ControllerBase
    {

    }
}

