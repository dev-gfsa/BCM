using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfStepsNotificationRepository : GenericRepository<WfStepsNotification>, IWfStepsNotificationRepository
    {
        private readonly ApplicationDbContext _context;

        public WfStepsNotificationRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;
        }

    }
}
