using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfAppGroupService : IGenericQueryService<WfAppGroupDto, WfAppGroupsVw>, IGenericWriteService<WfAppGroupDto, WfAppGroupEditDto>
    {
    }
}
