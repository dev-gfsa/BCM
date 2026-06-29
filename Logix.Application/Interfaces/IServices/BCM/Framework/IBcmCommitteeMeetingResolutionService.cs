using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMeetingResolutionService : IGenericQueryService<BcmCommitteeMeetingResolutionDto, BcmCommitteeMeetingResolution>, IGenericWriteService<BcmCommitteeMeetingResolutionAddDto, BcmCommitteeMeetingResolutionEditDto> //CommitteeMeetingResolution 
    {
    }

}
