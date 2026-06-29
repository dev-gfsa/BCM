using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmExternalCommunicationChannelRepository : GenericRepository<BcmExternalCommunicationChannel>, IBcmExternalCommunicationChannelRepository
    {
        private readonly ApplicationDbContext context;

        public BcmExternalCommunicationChannelRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
