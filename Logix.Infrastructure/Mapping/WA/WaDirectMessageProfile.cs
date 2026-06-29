using AutoMapper;
using Logix.Application.DTOs.WA;
using Logix.Domain.WA;

namespace Logix.Infrastructure.Mapping.WA
{
    public class WaDirectMessageProfile : Profile
    {
        public WaDirectMessageProfile()
        {
            CreateMap<WaDirectMessageDto, WaDirectMessage>().ReverseMap();
        }
    }
}
