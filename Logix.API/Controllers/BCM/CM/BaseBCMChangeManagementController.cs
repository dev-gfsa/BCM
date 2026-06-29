using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.CM
{
    [Route($"api/{ApiConfig.ApiVersion}/CM/[controller]")]
    [ApiController]
    public abstract class BaseBCMChangeManagementController : ControllerBase
    {

    }
}
