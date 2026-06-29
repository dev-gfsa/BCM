using System.Linq.Expressions;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IRepositories.WF
{
    public interface IWfApplicationRepository : IGenericRepository<WfApplication>
    {
        Task<IEnumerable<WfApplicationsVw>> GetAllView(Expression<Func<WfApplicationsVw, bool>> expression);

    }
}
