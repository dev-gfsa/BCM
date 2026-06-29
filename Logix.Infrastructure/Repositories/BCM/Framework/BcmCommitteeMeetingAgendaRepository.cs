using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingAgendaRepository : GenericRepository<BcmCommitteeMeetingAgenda>, IBcmCommitteeMeetingAgendaRepository //CommitteeMeetingAgenda 
    {
        public BcmCommitteeMeetingAgendaRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
