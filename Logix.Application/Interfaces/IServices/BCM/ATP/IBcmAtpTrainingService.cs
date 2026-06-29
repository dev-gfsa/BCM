using Logix.Application.DTOs.BCM.ATP;
using Logix.Domain.BCM.ATP;

namespace Logix.Application.Interfaces.IServices.BCM.ATP
{
    public interface IBcmAtpTrainingService : IGenericQueryService<BcmAtpTrainingDto, BcmAtpTrainingVw>, IGenericWriteService<BcmAtpTrainingDto, BcmAtpTrainingEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
