using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfDynamicAttributeProfile : Profile
    {
        public WfDynamicAttributeProfile()
        {
            CreateMap<WfDynamicAttributeDto, WfDynamicAttribute>().ReverseMap();
        }
    }
}
