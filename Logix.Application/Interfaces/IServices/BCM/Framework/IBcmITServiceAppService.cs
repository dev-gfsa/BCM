using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmITServiceAppService : IGenericQueryService<BcmITServiceAppDto, BcmITServiceApp>, IGenericWriteService<BcmITServiceAppAddDto, BcmITServiceAppEditDto> //ITServiceApp 
    {
    }

}
