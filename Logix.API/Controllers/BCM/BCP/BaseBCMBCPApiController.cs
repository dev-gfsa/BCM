using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.BCP
{
    [Route($"api/{ApiConfig.ApiVersion}/BCP/[controller]")]
    [ApiController]
    public abstract class BaseBCMBCPApiController : ControllerBase //BCP
    {
    }
}
