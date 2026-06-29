using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpSupportingDocumentRepository : GenericRepository<BcmBcpSupportingDocument>, IBcmBcpSupportingDocumentRepository //BcpSupportingDocument 
    {
        public BcmBcpSupportingDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
