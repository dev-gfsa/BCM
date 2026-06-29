using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCM.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaCorrectiveActionMeetingAttendanceRepository : GenericRepository<BcmBcaCorrectiveActionMeetingAttendance>, IBcmBcaCorrectiveActionMeetingAttendanceRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaCorrectiveActionMeetingAttendanceRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
