using System.Linq.Expressions;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IRepositories.BCM.BIA
{
    public interface IBcmBiaImpactRepository : IGenericRepository<BcmBiaImpact> //BiaImpact 
    {
        Task<BcmBiaImpact?> GetOneImpact(Expression<Func<BcmBiaImpact, bool>> expression);
    }
}
