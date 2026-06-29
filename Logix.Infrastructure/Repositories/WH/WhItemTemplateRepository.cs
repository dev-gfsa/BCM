using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhItemTemplateRepository : GenericRepository<WhItemTemplate>, IWhItemTemplateRepository
    {
        public WhItemTemplateRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
