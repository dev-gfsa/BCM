using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhItemProfile : Profile
    {
        public WhItemProfile()
        {
            CreateMap<WhItemDto, WhItem>().ReverseMap();
            CreateMap<WhItemEditDto, WhItem>().ReverseMap();
            CreateMap<WhItemEditDto, WhItemDto>().ReverseMap();
        }
    }
}
