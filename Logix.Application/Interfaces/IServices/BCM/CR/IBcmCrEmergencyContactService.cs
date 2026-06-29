using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrEmergencyContactService : IGenericQueryService<BcmCrEmergencyContactDto, BcmCrEmergencyContactVw>, IGenericWriteService<BcmCrEmergencyContactAddDto, BcmCrEmergencyContactEditDto> //BcmCrEmergencyContact 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}