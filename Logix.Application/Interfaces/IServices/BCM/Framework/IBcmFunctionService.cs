using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmFunctionService : IGenericQueryService<BcmFunctionDto, BcmFunction>, IGenericWriteService<BcmFunctionAddDto, BcmFunctionEditDto> //Function 
    {
    }

}
