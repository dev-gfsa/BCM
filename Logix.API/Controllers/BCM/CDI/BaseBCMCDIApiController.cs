using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.CDI

{
    [Route($"api/{ApiConfig.ApiVersion}/CDI/[controller]")]
    [ApiController]
    public abstract class BaseBCMCDIApiController : ControllerBase //CDI

    {


    }
}
