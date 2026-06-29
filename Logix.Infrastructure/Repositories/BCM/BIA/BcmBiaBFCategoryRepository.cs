using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaBFCategoryRepository : GenericRepository<BcmBiaBFCategory>, IBcmBiaBFCategoryRepository //BiaBFCategory 
    {
       
        public BcmBiaBFCategoryRepository(ApplicationDbContext context) : base(context)
        {
           
        }

        

    }
}
