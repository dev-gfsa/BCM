using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{



    public class WhUnitRepository : GenericRepository<WhUnit>, IWhUnitRepository
    {
        public WhUnitRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
