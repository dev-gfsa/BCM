using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfStepService : IGenericQueryService<WfStepDto, WfStepsVw>, IGenericWriteService<WfStepDto, WfStepEditDto>
    {
    }
}
