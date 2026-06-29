using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaCorrectiveActionsReposrtDetialService : IGenericQueryService<BcmBcaCorrectiveActionsReposrtDetialDto, BcmBcaCorrectiveActionsReposrtDetial>, IGenericWriteService<BcmBcaCorrectiveActionsReposrtDetialDto, BcmBcaCorrectiveActionsReposrtDetialEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
