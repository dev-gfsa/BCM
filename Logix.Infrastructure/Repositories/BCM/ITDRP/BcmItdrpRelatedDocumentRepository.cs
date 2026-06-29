using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpRelatedDocumentRepository : GenericRepository<BcmItdrpRelatedDocument>, IBcmItdrpRelatedDocumentRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpRelatedDocumentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
