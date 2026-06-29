using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmEmployeePositionService : IGenericQueryService<BcmEmployeePositionDto, BcmEmployeePosition>, IGenericWriteService<BcmEmployeePositionAddDto, BcmEmployeePositionEditDto> //EmployeePosition 
    {
    }

}
