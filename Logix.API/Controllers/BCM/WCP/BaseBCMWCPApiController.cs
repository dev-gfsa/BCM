using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.BCM.WCP

{
    [Route($"api/{ApiConfig.ApiVersion}/WCP/[controller]")]
    [ApiController]
    public abstract class BaseBCMWCPApiController : ControllerBase //Framework
    {


    }
}
