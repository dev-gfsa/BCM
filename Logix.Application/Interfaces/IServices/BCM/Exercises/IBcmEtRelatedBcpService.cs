using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtRelatedBcpService : IGenericQueryService<BcmEtRelatedBcpDto, BcmEtRelatedBcpVw>, IGenericWriteService<BcmEtRelatedBcpAddDto, BcmEtRelatedBcpEditDto>
    {

    }
}
