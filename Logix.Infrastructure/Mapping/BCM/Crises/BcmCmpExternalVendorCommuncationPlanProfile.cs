using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpExternalVendorCommuncationPlanProfile : Profile

    {
        public BcmCmpExternalVendorCommuncationPlanProfile()
        {
            CreateMap<BcmCmpExternalVendorCommuncationDto, BcmCmpExternalVendorCommuncation>().ReverseMap();

            CreateMap<BcmCmpExternalVendorCommuncationAddDto, BcmCmpExternalVendorCommuncation>().ReverseMap();

            CreateMap<BcmCmpExternalVendorCommuncationEditDto, BcmCmpExternalVendorCommuncation>().ReverseMap();


        }

    }


}
