using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtTableTopPersonsInvolvedService : IGenericQueryService<BcmEtTableTopPersonsInvolvedDto, BcmEtTableTopPersonsInvolvedVw>, IGenericWriteService<BcmEtTableTopPersonsInvolvedAddDto, BcmEtTableTopPersonsInvolvedEditDto>
    {

    }

}
