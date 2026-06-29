using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IRepositories.BCM.Risk
{
    public interface IBcmRiskRepository : IGenericRepository<BcmRisk>
    {
        Task<IEnumerable<dynamic>> GetRiskAssessmentMatrixInitial();
    }
}
