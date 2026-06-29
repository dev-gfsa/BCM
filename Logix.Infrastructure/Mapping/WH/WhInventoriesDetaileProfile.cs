using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhInventoriesDetaileProfile : Profile
    {
        public WhInventoriesDetaileProfile()
        {
            CreateMap<WhInventoriesDetaileDto, WhInventoriesDetaile>().ReverseMap();
            CreateMap<WhInventoriesDetaileEditDto, WhInventoriesDetaile>().ReverseMap();
            CreateMap<WhInventoriesDetaileEditDto, WhInventoriesDetaileDto>().ReverseMap();
        }
    }
}
