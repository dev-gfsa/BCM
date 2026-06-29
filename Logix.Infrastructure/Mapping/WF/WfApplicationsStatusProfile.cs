using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfApplicationsStatusProfile : Profile
    {
        public WfApplicationsStatusProfile()
        {
            CreateMap<WfApplicationsStatusDto, WfApplicationsStatus>().ReverseMap();
        }
    }
}
