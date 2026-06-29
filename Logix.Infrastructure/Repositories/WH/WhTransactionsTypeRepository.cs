using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhTransactionsTypeRepository : GenericRepository<WhTransactionsType>, IWhTransactionsTypeRepository
    {
        public WhTransactionsTypeRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
