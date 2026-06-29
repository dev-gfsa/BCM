using Logix.Application.Interfaces.IRepositories;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories
{
    public class SysFileRepository : GenericRepository<SysFile>, ISysFileRepository
    {
        public SysFileRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
