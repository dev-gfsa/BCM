using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpImpcatedApplicationProfile : Profile

    {
        public BcmCmpImpcatedApplicationProfile()
        {
            CreateMap<BcmCmpImpcatedApplicationDto, BcmCmpImpcatedApplication>().ReverseMap();

            CreateMap<BcmCmpImpcatedApplicationAddDto, BcmCmpImpcatedApplication>().ReverseMap();

            CreateMap<BcmCmpImpcatedApplicationEditDto, BcmCmpImpcatedApplication>().ReverseMap();


        }

    }


}
