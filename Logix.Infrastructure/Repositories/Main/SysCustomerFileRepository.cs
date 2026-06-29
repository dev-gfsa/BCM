using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysCustomerFileRepository : GenericRepository<SysCustomerFile>, ISysCustomerFileRepository
    {
        public SysCustomerFileRepository(ApplicationDbContext context) : base(context)
        {

        }
    }

}
