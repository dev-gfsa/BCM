using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpImpcatedProcessesByEventProfile : Profile

    {
        public BcmCmpImpcatedProcessesByEventProfile()
        {
            CreateMap<BcmCmpImpcatedProcessesByEventDto, BcmCmpImpcatedProcessesByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedProcessesByEventAddDto, BcmCmpImpcatedProcessesByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedProcessesByEventEditDto, BcmCmpImpcatedProcessesByEvent>().ReverseMap();


        }

    }


}
