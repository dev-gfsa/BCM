using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfDynamicAttributeService : IGenericQueryService<WfDynamicAttributeDto, WfDynamicAttributesVw>, IGenericWriteService<WfDynamicAttributeDto, WfDynamicAttributeDto>
    {
    }
}
