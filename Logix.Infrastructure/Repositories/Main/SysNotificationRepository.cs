using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysNotificationRepository : GenericRepository<SysNotification>, ISysNotificationRepository
    {
        public SysNotificationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
