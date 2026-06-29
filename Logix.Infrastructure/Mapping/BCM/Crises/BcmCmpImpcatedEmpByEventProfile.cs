using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpImpcatedEmpByEventProfile : Profile

    {
        public BcmCmpImpcatedEmpByEventProfile()
        {
            CreateMap<BcmCmpImpcatedEmpByEventDto, BcmCmpImpcatedEmpByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedEmpByEventAddDto, BcmCmpImpcatedEmpByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedEmpByEventEditDto, BcmCmpImpcatedEmpByEvent>().ReverseMap();


        }

    }


}
