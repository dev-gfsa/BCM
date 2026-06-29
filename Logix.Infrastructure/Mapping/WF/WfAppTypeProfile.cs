using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfAppTypeProfile : Profile
    {
        public WfAppTypeProfile()
        {
            CreateMap<WfAppTypeDto, WfAppType>().ReverseMap();
            CreateMap<WfAppTypeEditDto, WfAppType>().ReverseMap();
        }
    }
}
