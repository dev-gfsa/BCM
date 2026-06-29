using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmDocumentRepository : GenericRepository<BcmDocument>, IBcmDocumentRepository //Document 
    {
        public BcmDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
