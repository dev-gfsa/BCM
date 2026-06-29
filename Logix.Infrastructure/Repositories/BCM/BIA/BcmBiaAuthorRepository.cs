using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaAuthorRepository : GenericRepository<BcmBiaAuthor>, IBcmBiaAuthorRepository //BiaAuthor 
    {
        public BcmBiaAuthorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
