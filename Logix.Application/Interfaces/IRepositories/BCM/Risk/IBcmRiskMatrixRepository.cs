using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IRepositories.BCM.Risk
{
    public interface IBcmRiskMatrixRepository : IGenericRepository<BcmRiskMatrix>
    {
        Task<IEnumerable<dynamic>> GetRiskAssessmentMatrixAfter();
        Task<IEnumerable<dynamic>> GetRiskRiskSummery();
    }
}
