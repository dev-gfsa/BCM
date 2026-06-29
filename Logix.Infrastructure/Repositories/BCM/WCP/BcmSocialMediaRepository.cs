

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmSocialMediaRepository : GenericRepository<BcmSocialMedia>, IBcmSocialMediaRepository //BcmSocialMedia 
    {
        public BcmSocialMediaRepository(ApplicationDbContext context) : base(context)
        {


        }
    }


}
