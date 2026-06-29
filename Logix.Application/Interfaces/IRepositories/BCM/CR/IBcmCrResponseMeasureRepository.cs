using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IRepositories.BCM.CR
{
    public interface IBcmCrResponseMeasureRepository : IGenericRepository<BcmCrResponseMeasure> //BcmCrResponseMeasure 
    {

        // Task<IEnumerable<BcmCrThreatsVw>> GetAllFromView(Expression<Func<BcmCrThreatsVw, bool>> expression);
        // Task AddAndReturn(BcmCrThreats item);
        // Task AddAndReturn(BcmCrImpactsLookUp item);
    }
}
