using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysTemplateRepository : GenericRepository<SysTemplate>, ISysTemplateRepository
    {
        public SysTemplateRepository(ApplicationDbContext context) : base(context)
        {

        }
    }

}
