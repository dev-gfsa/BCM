using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopProposalParticularProfile : Profile
    {
        public BcmCopProposalParticularProfile()
        {
            CreateMap<BcmCopProposalParticularDto, BcmCopProposalParticular>().ReverseMap();
            CreateMap<BcmCopProposalParticularEditDto, BcmCopProposalParticular>().ReverseMap();
            CreateMap<BcmCopProposalParticularEditDto, BcmCopProposalParticularDto>().ReverseMap();
        }
    }
}
