using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanReviewerRepository : GenericRepository<BcmBcpPlanReviewer>, IBcmBcpPlanReviewerRepository //BcpPlanReviewer 
    {
        public BcmBcpPlanReviewerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
