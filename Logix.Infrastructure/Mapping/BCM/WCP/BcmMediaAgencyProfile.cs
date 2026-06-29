using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmMediaAgencyProfile : Profile //BcmMediaAgency 
    {
        public BcmMediaAgencyProfile()
        {
            CreateMap<BcmMediaAgencyDto, BcmMediaAgency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmMediaAgencyAddDto, BcmMediaAgency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmMediaAgencyEditDto, BcmMediaAgency>().ReverseMap();
        }
    }


}

