using AutoMapper;
using Logix.Application.DTOs.WA;
using Logix.Domain.WA;

namespace Logix.Infrastructure.Mapping.WA
{
    public class WaWhatsappSettingProfile : Profile
    {
        public WaWhatsappSettingProfile()
        {
            CreateMap<WaWhatsappSettingDto, WaWhatsappSetting>().ReverseMap();
        }
    }


}
