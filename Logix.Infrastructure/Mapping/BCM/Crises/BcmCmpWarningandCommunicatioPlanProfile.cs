using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpWarningandCommunicatioPlanProfile : Profile

    {
        public BcmCmpWarningandCommunicatioPlanProfile()
        {
            CreateMap<BcmCmpWarningandCommunicatioPlanDto, BcmCmpWarningandCommunicatioPlan>().ReverseMap();

            CreateMap<BcmCmpWarningandCommunicatioPlanAddDto, BcmCmpWarningandCommunicatioPlan>().ReverseMap();

            CreateMap<BcmCmpWarningandCommunicatioPlanEditDto, BcmCmpWarningandCommunicatioPlan>().ReverseMap();


        }

    }


}
