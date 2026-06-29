using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysScreenWorkflowService : IGenericQueryService<SysScreenWorkflowDto, SysScreenWorkflow>, IGenericWriteService<SysScreenWorkflowDto, SysScreenWorkflowDto>
    {

    }
}
