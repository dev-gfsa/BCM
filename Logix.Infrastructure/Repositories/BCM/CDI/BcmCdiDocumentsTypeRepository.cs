using Logix.Application.Interfaces.IRepositories.BCM.CDI;
using Logix.Domain.BCM.CDI;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BcmCdiDocumentsTypeRepository : GenericRepository<BcmCdiDocumentsType>, IBcmCdiDocumentsTypeRepository //BcmCdiDocumentsType 
    {
        private readonly ApplicationDbContext context;
        public BcmCdiDocumentsTypeRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
