using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationDepartmentService : IGenericQueryService<BcmApplicationDepartmentDto, BcmApplicationDepartment>, IGenericWriteService<BcmApplicationDepartmentAddDto, BcmApplicationDepartmentEditDto> //Application 
    {
    }

}
