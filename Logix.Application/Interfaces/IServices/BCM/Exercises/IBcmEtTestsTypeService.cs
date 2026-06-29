using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtTestsTypeService : IGenericQueryService<BcmEtTestsTypeDto, BcmEtTestsType>, IGenericWriteService<BcmEtTestsTypeAddDto, BcmEtTestsTypeEditDto>
    {

    }

}
