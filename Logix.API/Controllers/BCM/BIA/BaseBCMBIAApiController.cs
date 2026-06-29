using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.BIA
{
    [Route($"api/{ApiConfig.ApiVersion}/BIA/[controller]")]
    [ApiController]
    public abstract class BaseBCMBIAApiController : ControllerBase //BIA
    {
    }
}
