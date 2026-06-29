using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.BCA
{
    [Route($"api/{ApiConfig.ApiVersion}/BCA/[controller]")]
    [ApiController]
    public abstract class BaseBCAApiController : ControllerBase
    {

    }
}
