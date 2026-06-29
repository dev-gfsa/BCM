using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmFunctionDepartmentService : IGenericQueryService<BcmFunctionDepartmentDto, BcmFunctionDepartment>, IGenericWriteService<BcmFunctionDepartmentAddDto, BcmFunctionDepartmentEditDto> //FunctionDepartment 
    {
    }

}
