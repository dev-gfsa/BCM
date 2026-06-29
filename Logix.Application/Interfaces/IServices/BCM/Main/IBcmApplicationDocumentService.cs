using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationDocumentService : IGenericQueryService<BcmApplicationDocumentDto, BcmApplicationDocument>, IGenericWriteService<BcmApplicationDocumentAddDto, BcmApplicationDocumentEditDto> //Application 
    {
    }

}
