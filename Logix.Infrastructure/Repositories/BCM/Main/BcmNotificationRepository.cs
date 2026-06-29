using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmNotificationRepository : GenericRepository<BcmNotification>, IBcmNotificationRepository
    {
        public BcmNotificationRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
