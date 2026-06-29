using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysCurrencyRepository : GenericRepository<SysCurrency>, ISysCurrencyRepository
    {
        public SysCurrencyRepository(ApplicationDbContext context) : base(context)
        {

        }
    }

}
