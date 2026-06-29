using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopProposalParticularsDocProfile : Profile
    {
        public BcmCopProposalParticularsDocProfile()
        {
            CreateMap<BcmCopProposalParticularsDocDto, BcmCopProposalParticularsDoc>().ReverseMap();
            CreateMap<BcmCopProposalParticularsDocEditDto, BcmCopProposalParticularsDoc>().ReverseMap();
            CreateMap<BcmCopProposalParticularsDocEditDto, BcmCopProposalParticularsDocDto>().ReverseMap();
        }
    }
}
