using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtCalenderYearService : IGenericQueryService<BcmEtCalenderYearDto, BcmEtCalenderYear>, IGenericWriteService<BcmEtCalenderYearAddDto, BcmEtCalenderYearEditeDto>
    {

        Task<IResult> IsActive(long id, CancellationToken cancellationToken = default);



    }

}
