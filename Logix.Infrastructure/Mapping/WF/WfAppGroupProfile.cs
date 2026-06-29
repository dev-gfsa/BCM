using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfAppGroupProfile : Profile
    {
        public WfAppGroupProfile()
        {
            CreateMap<WfAppGroupDto, WfAppGroup>().ReverseMap();
            CreateMap<WfAppGroupEditDto, WfAppGroup>().ReverseMap();
        }
    }
}
