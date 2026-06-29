using Logix.Application.DTOs.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ICrmEmailTemplateAttachService : IGenericQueryService<CrmEmailTemplateAttachDto>, IGenericWriteService<CrmEmailTemplateAttachDto, CrmEmailTemplateAttachEditDto>
    {
    }
}
