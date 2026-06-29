using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysExchangeRateRepository : IGenericRepository<SysExchangeRate>
    {
        Task<IEnumerable<SysExchangeRateListVW>> GetAllVW();
    }
}
