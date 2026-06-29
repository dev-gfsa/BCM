using Logix.Application.DTOs.BCM.ATP;
using Logix.Domain.BCM.ATP;

namespace Logix.Application.Interfaces.IServices.BCM.ATP
{
    public interface IBcmAtpTypeoftrainingService : IGenericQueryService<BcmAtpTypeoftrainingDto, BcmAtpTypeoftraining>, IGenericWriteService<BcmAtpTypeoftrainingDto, BcmAtpTypeoftrainingEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
