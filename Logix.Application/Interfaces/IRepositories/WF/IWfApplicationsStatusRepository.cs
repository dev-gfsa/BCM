using Logix.Application.DTOs.WF;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IRepositories.WF
{
    public interface IWfApplicationsStatusRepository : IGenericRepository<WfApplicationsStatus>
    {
        Task<string> InsertApplicationsStatus(WfApplicationsStatusDto entity);

    }
}
