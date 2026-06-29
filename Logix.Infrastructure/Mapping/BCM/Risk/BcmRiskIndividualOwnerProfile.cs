using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskIndividualOwnerProfile : Profile
    {
        public BcmRiskIndividualOwnerProfile()
        {
            CreateMap<BcmRiskIndividualOwnerDto, BcmRiskIndividualOwner>().ReverseMap();
            CreateMap<BcmRiskIndividualOwnerEditDto, BcmRiskIndividualOwner>().ReverseMap();
            CreateMap<BcmRiskIndividualOwnerEditDto, BcmRiskIndividualOwnerDto>().ReverseMap();
        }
    }
}
