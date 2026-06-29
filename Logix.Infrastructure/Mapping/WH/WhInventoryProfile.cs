using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhInventoryProfile : Profile
    {
        public WhInventoryProfile()
        {
            CreateMap<WhInventoryDto, WhInventory>().ReverseMap();
            CreateMap<WhInventoryEditDto, WhInventory>().ReverseMap();
            CreateMap<WhInventoryEditDto, WhInventoryDto>().ReverseMap();
        }
    }
}
