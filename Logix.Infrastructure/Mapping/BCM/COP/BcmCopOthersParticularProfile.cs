using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopOthersParticularProfile : Profile
    {
        public BcmCopOthersParticularProfile()
        {
            CreateMap<BcmCopOthersParticularDto, BcmCopOthersParticular>().ReverseMap();
            CreateMap<BcmCopOthersParticularEditDto, BcmCopOthersParticular>().ReverseMap();
            CreateMap<BcmCopOthersParticularEditDto, BcmCopOthersParticularDto>().ReverseMap();
        }
    }
}
