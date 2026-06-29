using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmITServiceAppDepartmentService : IGenericQueryService<BcmITServiceAppDepartmentDto, BcmITServiceAppDepartment>, IGenericWriteService<BcmITServiceAppDepartmentAddDto, BcmITServiceAppDepartmentEditDto> //ITServiceAppDepartment 
    {
    }

}
