using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhUnitProfile : Profile
    {
        public WhUnitProfile()
        {
            CreateMap<WhUnitDto, WhUnit>().ReverseMap();
            CreateMap<WhUnitEditDto, WhUnit>().ReverseMap();
            CreateMap<WhUnitEditDto, WhUnitDto>().ReverseMap();
        }
    }
}
