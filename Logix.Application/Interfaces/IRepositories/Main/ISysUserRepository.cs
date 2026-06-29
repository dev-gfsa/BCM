using System.Linq.Expressions;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysUserRepository : IGenericRepository<SysUser>
    {
        Task<SysUserVw> Login(string username, string password, long facilityId);
        Task<IEnumerable<SysUserVw>> GetUsersByEmpId(int empId, long userId);
        Task<IEnumerable<SysUserVw>> GetAllFromView(Expression<Func<SysUserVw, bool>> expression);

    }
}
