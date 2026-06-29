using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRelatedDocumentRepository : GenericRepository<BcmRiskRelatedDocument>, IBcmRiskRelatedDocumentRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskRelatedDocumentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
