using AutoMapper;
using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Infrastructure.Mapping.BCM.cop
{
    public class BcmCopOutsourcingproposalProfile : Profile
    {
        public BcmCopOutsourcingproposalProfile()
        {
            CreateMap<BcmCopOutsourcingproposalDto, BcmCopOutsourcingproposal>().ReverseMap();
            CreateMap<BcmCopOutsourcingproposalEditDto, BcmCopOutsourcingproposal>().ReverseMap();
            CreateMap<BcmCopOutsourcingproposalEditDto, BcmCopOutsourcingproposalDto>().ReverseMap();
        }
    }
}
