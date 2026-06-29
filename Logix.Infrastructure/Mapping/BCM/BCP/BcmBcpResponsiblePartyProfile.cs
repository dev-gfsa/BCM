using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpResponsiblePartyProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpResponsiblePartyProfile()
        {
            CreateMap<BcmBcpResponsiblePartyDto, BcmBcpResponsibleParty>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpResponsiblePartyEditDto, BcmBcpResponsiblePartyDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpResponsiblePartyEditDto, BcmBcpResponsibleParty>().ReverseMap();
        }
    }
}
