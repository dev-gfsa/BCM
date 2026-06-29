using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysCurrencyService : IGenericQueryService<SysCurrencyDto, SysCurrencyListVw>, IGenericWriteService<SysCurrencyDto, SysCurrencyEditDto>
    {

    }
}
