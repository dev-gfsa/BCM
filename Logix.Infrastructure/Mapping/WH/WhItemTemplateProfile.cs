using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class WhItemTemplateProfile : Profile
    {
        public WhItemTemplateProfile()
        {
            CreateMap<WhItemTemplateDto, WhItemTemplate>().ReverseMap();
            CreateMap<WhItemTemplateEditDto, WhItemTemplate>().ReverseMap();
            CreateMap<WhItemTemplateEditDto, WhItemTemplateDto>().ReverseMap();
        }
    }
}
