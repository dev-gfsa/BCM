using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Sales
{
    [Route($"api/{ApiConfig.ApiVersion}/Sales/[controller]")]
    [ApiController]
    public abstract class BaseSalesApiController : ControllerBase
    {
      
    }


}
