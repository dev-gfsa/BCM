using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpItlocationProfile : Profile
    {
        public BcmItdrpItlocationProfile()
        {
            CreateMap<BcmItdrpItlocationDto, BcmItdrpItlocation>().ReverseMap();
            CreateMap<BcmItdrpItlocationEditDto, BcmItdrpItlocation>().ReverseMap();
            CreateMap<BcmItdrpItlocationEditDto, BcmItdrpItlocationDto>().ReverseMap();
        }
    }
}
