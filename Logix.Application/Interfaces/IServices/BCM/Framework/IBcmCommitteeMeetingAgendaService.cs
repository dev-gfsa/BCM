using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMeetingAgendaService : IGenericQueryService<BcmCommitteeMeetingAgendaDto, BcmCommitteeMeetingAgenda>, IGenericWriteService<BcmCommitteeMeetingAgendaAddDto, BcmCommitteeMeetingAgendaEditDto> //CommitteeMeetingAgenda 
    {
    }

}
