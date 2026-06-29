using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpInternalBcmcontactProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpInternalBcmcontactProfile()
        {
            CreateMap<BcmBcpInternalBcmcontactDto, BcmBcpInternalBcmcontact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpInternalBcmcontactEditDto, BcmBcpInternalBcmcontactDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpInternalBcmcontactEditDto, BcmBcpInternalBcmcontact>().ReverseMap();
        }
    }
}
