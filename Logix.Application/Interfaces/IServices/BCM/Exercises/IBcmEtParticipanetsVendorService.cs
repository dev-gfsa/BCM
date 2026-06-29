using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtParticipanetsVendorService : IGenericQueryService<BcmEtParticipanetsVendorDto, BcmEtParticipanetsVendorsVw>, IGenericWriteService<BcmEtParticipanetsVendorAddDto, BcmEtParticipanetsVendorEditDto>
    {

    }
}
