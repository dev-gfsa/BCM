using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfDynamicValueProfile : Profile
    {
        public WfDynamicValueProfile()
        {
            CreateMap<WfDynamicValueDto, WfDynamicValue>().ReverseMap();
            CreateMap<WfDynamicValueEditDto, WfDynamicValue>().ReverseMap();
        }
    }
}
