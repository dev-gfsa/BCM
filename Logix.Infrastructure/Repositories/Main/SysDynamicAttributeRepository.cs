using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysDynamicAttributeRepository : GenericRepository<SysDynamicAttribute>, ISysDynamicAttributeRepository
    {
        public SysDynamicAttributeRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
