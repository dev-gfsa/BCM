using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IRepositories.BCM.BIA
{
    public interface IBcmBiaDependencyRepository : IGenericRepository<BcmBiaDependency> //BiaDependency 
    {
        Task<IEnumerable<BcmBiaDependencyDto>> GetAllDependency(long BIAId);
    }
}
