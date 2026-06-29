using System.Linq.Expressions;
using Logix.Domain.WF;

namespace Logix.Application.Interfaces.IRepositories.WF
{
    public interface IWfDynamicAttributeRepository : IGenericRepository<WfDynamicAttribute>
    {
        Task<IEnumerable<WfDynamicAttributesVw>> GetAllView(Expression<Func<WfDynamicAttributesVw, bool>> expression);


    }
}
