using AutoMapper;
using Logix.Application.DTOs.WA;
using Logix.Domain.WA;

namespace Logix.Infrastructure.Mapping.WA
{
    public class WaTemplateMessageValueProfile : Profile
    {
        public WaTemplateMessageValueProfile()
        {
            CreateMap<WaTemplateMessageValueDto, WaTemplateMessageValue>().ReverseMap();
        }
    }


}
