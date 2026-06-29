using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysCustomerContactRepository : GenericRepository<SysCustomerContact>, ISysCustomerContactRepository
    {
        public SysCustomerContactRepository(ApplicationDbContext context) : base(context)
        {

        }
    }

}
