using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{
    [Route($"api/{ApiConfig.ApiVersion}/Crises/[controller]")]
    [ApiController]
    public abstract class BaseBCMCrisesApiController : ControllerBase
    {

    }
}

