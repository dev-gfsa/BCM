using System.Linq.Expressions;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaBFCategoryService : IGenericQueryService<BcmBiaBFCategoryDto, BcmBiaBFCategory>, IGenericWriteService<BcmBiaBFCategoryAddDto, BcmBiaBFCategoryEditDto> //BiaBFCategory 
    {
        Task<IResult<BcmBiaBFCategoryEditOptionListDto>> UpdateOptionList(BcmBiaBFCategoryEditOptionListDto entity, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<BcmBiaBFCategoryVW>>> GetAllBFCategory(Expression<Func<BcmBiaBFCategoryDto, bool>> expression, string includes, CancellationToken cancellationToken = default);

    }

}
