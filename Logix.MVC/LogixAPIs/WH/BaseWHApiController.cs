using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.WH
{
    [Route($"api/{ApiConfig.ApiVersion}/WH/[controller]")]
    [ApiController]
    public abstract class BaseWHApiController : ControllerBase
    {

    }
}
