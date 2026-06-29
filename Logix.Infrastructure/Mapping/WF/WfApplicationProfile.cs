using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfApplicationProfile : Profile
    {
        public WfApplicationProfile()
        {
            CreateMap<WfApplicationDto, WfApplication>().ReverseMap();
            CreateMap<WfApplicationEditDto, WfApplication>().ReverseMap();
        }
    }
}
