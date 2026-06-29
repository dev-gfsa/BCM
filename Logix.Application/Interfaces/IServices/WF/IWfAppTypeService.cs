using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfAppTypeService : IGenericQueryService<WfAppTypeDto, WfAppTypeVw>, IGenericWriteService<WfAppTypeDto, WfAppTypeEditDto>
    {
        Task<IResult<IEnumerable<FormsPermissionDtoVM>>> Update(IEnumerable<FormsPermissionDtoVM> entities, CancellationToken cancellationToken = default);
    }
}
