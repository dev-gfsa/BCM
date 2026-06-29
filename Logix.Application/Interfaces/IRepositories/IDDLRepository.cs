using System.Linq.Expressions;
using Logix.Application.Common;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IDDLRepository
    {
        Task<List<DDLItem<TValue>>> GetDDL<T, TValue>(Expression<Func<T, bool>> where, Expression<Func<T, string>> nameSelector, Expression<Func<T, TValue>> valueSelector) where T : class;
    }
}
