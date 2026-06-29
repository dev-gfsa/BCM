using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmDocumentReviewerRepository : GenericRepository<BcmDocumentReviewer>, IBcmDocumentReviewerRepository //DocumentReviewer 
    {
        public BcmDocumentReviewerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
