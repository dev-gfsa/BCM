using System.Linq.Expressions;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;

namespace Logix.Application.Services
{
    public class DDLService : IDDLService
    {
        private readonly IDDLRepository ddlRepository;

        public DDLService(IDDLRepository ddlRepository)
        {
            this.ddlRepository = ddlRepository;
        }

        public async Task<List<DDLItem<TValue>>> GetDDL<T, TValue>(string valueProperty, string nameProperty, Expression<Func<T, bool>> where) where T : class
        {
            try
            {
                var parameter = Expression.Parameter(typeof(T));
                var nameSelector = Expression.Lambda<Func<T, string>>(
                    Expression.PropertyOrField(parameter, nameProperty),
                    parameter
                );
                var valueSelector = Expression.Lambda<Func<T, TValue>>(
                    Expression.Convert(Expression.PropertyOrField(parameter, valueProperty), typeof(TValue)),
                    parameter
                );
                var ddlItems = await ddlRepository.GetDDL(where, nameSelector, valueSelector);
                //var ddlist = new SelectList(ddlItems, "Value", "Name", 0);
                return ddlItems;
            }
            catch (Exception exc)
            {
                throw;
            }
        }
    }
}
