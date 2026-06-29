

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpMediaPressReleaseTypeRepository : GenericRepository<BcmWcpMediaPressReleaseType>, IBcmWcpMediaPressReleaseTypeRepository //BcmWcpMediaPressReleaseType 
    {
        public BcmWcpMediaPressReleaseTypeRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}