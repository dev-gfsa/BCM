using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Infrastructure.Mapping.WF
{
    public class WfLookUpCatagoryProfile : Profile
    {
        public WfLookUpCatagoryProfile()
        {
            CreateMap<WfLookUpCatagoryDto, WfLookUpCatagory>().ReverseMap();
            CreateMap<WfLookUpCatagoryDto, WfLookUpCatagory>().ReverseMap();
        }
    }
}
