using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpResponsiblePartyTypeProfile : Profile //BcpResponsiblePartyType 
    {
        public BcmBcpResponsiblePartyTypeProfile()
        {
            CreateMap<BcmBcpResponsiblePartyTypeDto, BcmBcpResponsiblePartyType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpResponsiblePartyTypeAddDto, BcmBcpResponsiblePartyType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpResponsiblePartyTypeEditDto, BcmBcpResponsiblePartyType>().ReverseMap();
        }
    }
}
