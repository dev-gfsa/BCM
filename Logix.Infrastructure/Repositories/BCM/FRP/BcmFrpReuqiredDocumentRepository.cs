

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpReuqiredDocumentRepository : GenericRepository<BcmFrpReuqiredDocument>,
        IBcmFrpReuqiredDocumentRepository //BcmFrpReuqiredDocument 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpReuqiredDocumentRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
