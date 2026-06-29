using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeRepository : GenericRepository<BcmCommittee>, IBcmCommitteeRepository //Committee 
    {
        public BcmCommitteeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
