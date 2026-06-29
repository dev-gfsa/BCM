using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmAffectedDocumentRepository : GenericRepository<BcmCmAffectedDocument>, IBcmCmAffectedDocumentRepository
    {
        public BcmCmAffectedDocumentRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
