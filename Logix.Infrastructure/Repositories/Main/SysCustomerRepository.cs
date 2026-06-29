using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysCustomerRepository : GenericRepository<SysCustomer>, ISysCustomerRepository
    {
        public SysCustomerRepository(ApplicationDbContext context) : base(context)
        {
        }




    }
}
