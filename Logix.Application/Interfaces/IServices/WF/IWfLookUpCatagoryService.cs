using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IServices.WF
{
    public interface IWfLookUpCatagoryService : IGenericQueryService<WfLookUpCatagoryDto, WfLookUpCatagory>, IGenericWriteService<WfLookUpCatagoryDto, WfLookUpCatagoryDto>
    {
    }
}
