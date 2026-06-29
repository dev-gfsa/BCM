using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfAppTypeTableProfile : Profile
    {
        public WfAppTypeTableProfile()
        {
            CreateMap<WfAppTypeTableDto, WfAppTypeTable>().ReverseMap();
            CreateMap<WfAppTypeTableDto, WfAppTypeTable>().ReverseMap();
        }
    }
}
