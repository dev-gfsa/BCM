using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysScreenService : IGenericQueryService<SysScreenDto, SysScreenVw>, IGenericWriteService<SysScreenDto, SysScreenDto>
    {

    }
}
