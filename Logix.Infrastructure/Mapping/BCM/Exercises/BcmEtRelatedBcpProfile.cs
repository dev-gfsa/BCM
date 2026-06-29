using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtRelatedBcpProfile : Profile

    {
        public BcmEtRelatedBcpProfile()
        {
            CreateMap<BcmEtRelatedBcpDto, BcmEtRelatedBcp>().ReverseMap();

            CreateMap<BcmEtRelatedBcpAddDto, BcmEtRelatedBcp>().ReverseMap();

            CreateMap<BcmEtRelatedBcpEditDto, BcmEtRelatedBcp>().ReverseMap();


        }

    }


}
