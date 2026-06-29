using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeVendorProfile : Profile //BcmBcpScopeVendor 
    {
        public BcmBcpScopeVendorProfile()
        {
            CreateMap<BcmBcpScopeVendorDto, BcmBcpScopeVendor>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeVendorEditDto, BcmBcpScopeVendor>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeVendorEditDto, BcmBcpScopeVendorDto>().ReverseMap();
        }
    }
}
