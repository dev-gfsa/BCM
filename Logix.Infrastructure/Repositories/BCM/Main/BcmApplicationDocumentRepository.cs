using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationDocumentRepository : GenericRepository<BcmApplicationDocument>, IBcmApplicationDocumentRepository //ApplicationDocument 
    {
        public BcmApplicationDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
