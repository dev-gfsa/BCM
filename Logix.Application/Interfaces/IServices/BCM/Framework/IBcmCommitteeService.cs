using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeService : IGenericQueryService<BcmCommitteeDto, BcmCommittee>, IGenericWriteService<BcmCommitteeAddDto, BcmCommitteeEditDto> //Committee 
    {
    }

}
