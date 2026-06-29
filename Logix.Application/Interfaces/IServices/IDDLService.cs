using System.Linq.Expressions;
using Logix.Application.Common;

namespace Logix.Application.Interfaces.IServices
{
    public interface IDDLService
    {
        Task<List<DDLItem<TValue>>> GetDDL<T, TValue>(string valueProperty, string nameProperty, Expression<Func<T, bool>> where) where T : class;
    }
}
