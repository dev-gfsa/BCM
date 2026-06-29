using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpVendorContactProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpVendorContactProfile()
        {
            CreateMap<BcmBcpVendorContactDto, BcmBcpVendorContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpVendorContactEditDto, BcmBcpVendorContactDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpVendorContactEditDto, BcmBcpVendorContact>().ReverseMap();
        }
    }
}
