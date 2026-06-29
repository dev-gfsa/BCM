using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfStepsTransactionProfile : Profile
    {
        public WfStepsTransactionProfile()
        {
            CreateMap<WfStepsTransactionDto, WfStepsTransaction>().ReverseMap();
            CreateMap<WfStepsTransactionEditDto, WfStepsTransaction>().ReverseMap();
        }
    }
}
