using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListItemRepository : GenericRepository<BcmCmpQualitativeAssessmentCheckListItem>, IBcmCmpQualitativeAssessmentCheckListItemRepository

    {
        public BcmCmpQualitativeAssessmentCheckListItemRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
