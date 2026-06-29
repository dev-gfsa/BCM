using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtExternalDependencyProfile : Profile

    {
        public BcmEtExternalDependencyProfile()
        {
            CreateMap<BcmEtExternalDependencyDto, BcmEtExternalDependency>().ReverseMap();

            CreateMap<BcmEtExternalDependencyAddDto, BcmEtExternalDependency>().ReverseMap();

            CreateMap<BcmEtExternalDependencyEditDto, BcmEtExternalDependency>().ReverseMap();


        }

    }



}
