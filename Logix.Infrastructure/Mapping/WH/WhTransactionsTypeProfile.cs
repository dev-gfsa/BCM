using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhTransactionsTypeProfile : Profile
    {
        public WhTransactionsTypeProfile()
        {
            CreateMap<WhTransactionsTypeDto, WhTransactionsType>().ReverseMap();
            CreateMap<WhTransactionsTypeEditDto, WhTransactionsType>().ReverseMap();
            CreateMap<WhTransactionsTypeEditDto, WhTransactionsTypeDto>().ReverseMap();
        }
    }
}
