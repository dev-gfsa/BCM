using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmDepartmentService : IGenericQueryService<BcmDepartmentDto, BcmDepartment>, IGenericWriteService<BcmDepartmentAddDto, BcmDepartmentEditDto> //Department 
    {
        Task<IResult<List<DepartmentTreeDto>>> GetDepartmentTree(CancellationToken cancellationToken=default);
    }

}
