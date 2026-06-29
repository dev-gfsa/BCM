using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysCustomerGroupAccountRepository : IGenericRepository<SysCustomerGroupAccount>
    {
        Task<IEnumerable<SysCustomerGroupAccountsVw>> GetAllVw();
    }
}
