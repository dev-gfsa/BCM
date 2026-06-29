using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfStatusProfile : Profile
    {
        public WfStatusProfile()
        {
            CreateMap<WfStatusDto, WfStatus>().ReverseMap();
            CreateMap<WfStatusEditDto, WfStatus>().ReverseMap();
        }
    }
}
