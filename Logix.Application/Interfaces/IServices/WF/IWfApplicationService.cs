using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfApplicationService : IGenericQueryService<WfApplicationDto, WfApplicationsVw>, IGenericWriteService<WfApplicationDto, WfApplicationEditDto>
    {
    }
}
