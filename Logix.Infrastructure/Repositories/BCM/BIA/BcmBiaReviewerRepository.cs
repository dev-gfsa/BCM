using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaReviewerRepository : GenericRepository<BcmBiaReviewer>, IBcmBiaReviewerRepository //BiaReviewer 
    {
        public BcmBiaReviewerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
