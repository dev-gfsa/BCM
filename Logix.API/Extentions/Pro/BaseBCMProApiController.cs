using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.Pro
{
    [Route($"api/{ApiConfig.ApiVersion}/Pro/[controller]")]
    [ApiController]
    public abstract class BaseBCMProApiController : ControllerBase //Pro
    {
    }
}
