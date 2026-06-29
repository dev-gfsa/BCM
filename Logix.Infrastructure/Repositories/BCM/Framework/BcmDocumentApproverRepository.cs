using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmDocumentApproverRepository : GenericRepository<BcmDocumentApprover>, IBcmDocumentApproverRepository //DocumentApprover 
    {
        public BcmDocumentApproverRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
