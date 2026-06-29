using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskContextCategoryService : IGenericQueryService<BcmRiskContextCategoryDto, BcmRiskContextCategory>, IGenericWriteService<BcmRiskContextCategoryDto, BcmRiskContextCategoryEditDto>
    {
    }
}
