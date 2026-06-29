using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRecoveryActivityPlanRepository : GenericRepository<BcmBcpRecoveryActivityPlan>, IBcmBcpRecoveryActivityPlanRepository //BcpRecoveryActivityPlan 
    {
       

        public BcmBcpRecoveryActivityPlanRepository(ApplicationDbContext context) : base(context)
        {
        
        }

       
    }
}
