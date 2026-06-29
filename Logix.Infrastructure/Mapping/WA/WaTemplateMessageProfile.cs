using AutoMapper;
using Logix.Application.DTOs.WA;
using Logix.Domain.WA;

namespace Logix.Infrastructure.Mapping.WA
{
    public class WaTemplateMessageProfile : Profile
    {
        public WaTemplateMessageProfile()
        {
            CreateMap<WaTemplateMessageDto, WaTemplateMessage>().ReverseMap();
        }
    }
}
