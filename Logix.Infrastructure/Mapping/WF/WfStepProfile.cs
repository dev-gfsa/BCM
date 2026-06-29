using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfStepProfile : Profile
    {
        public WfStepProfile()
        {
            CreateMap<WfStepDto, WfStep>().ReverseMap();
            CreateMap<WfStepEditDto, WfStep>().ReverseMap();
        }
    }
}
