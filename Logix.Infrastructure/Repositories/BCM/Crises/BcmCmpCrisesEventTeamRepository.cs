using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCrisesEventTeamRepository : GenericRepository<BcmCmpCrisesEventTeam>, IBcmCmpCrisesEventTeamRepository

    {
        public BcmCmpCrisesEventTeamRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
