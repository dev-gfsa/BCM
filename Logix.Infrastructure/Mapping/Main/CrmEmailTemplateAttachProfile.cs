using AutoMapper;
using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Infrastructure.Mapping.Main
{
    public class CrmEmailTemplateAttachProfile : Profile
    {
        public CrmEmailTemplateAttachProfile()
        {
            CreateMap<CrmEmailTemplateAttachDto, CrmEmailTemplateAttach>().ReverseMap();

            CreateMap<CrmEmailTemplateAttachEditDto, CrmEmailTemplateAttach>().ReverseMap();
        }
    }

}
