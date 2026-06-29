using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeMeetingAgendaProfile : Profile //CommitteeMeetingAgenda 
    {
        public BcmCommitteeMeetingAgendaProfile()
        {
            CreateMap<BcmCommitteeMeetingAgendaDto, BcmCommitteeMeetingAgenda>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeMeetingAgendaAddDto, BcmCommitteeMeetingAgenda>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeMeetingAgendaEditDto, BcmCommitteeMeetingAgenda>().ReverseMap();
        }
    }
}
