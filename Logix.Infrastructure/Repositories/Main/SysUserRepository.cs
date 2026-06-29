using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysUserRepository : GenericRepository<SysUser>, ISysUserRepository
    {
        private readonly ApplicationDbContext context;

        public SysUserRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<SysUserVw>> GetUsersByEmpId(int empId, long userId)
        {
            return await context.SysUserVws.Where(u => u.EmpId == empId && u.EmpId != 0 && u.UserId != userId && u.Enable == 1 && u.Isdel == false).ToListAsync();
        }

        public async Task<SysUserVw> Login(string username, string password, long facilityId)
        {
            try
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    throw new ArgumentNullException("يرجى ادخال اسم المستخدم وكلمة المرور");
                }
                var getuser = context.SysUserVws.FromSqlRaw("SELECT * FROM [SYS_USER_VW] WHERE USER_NAME={0} AND dbo.Sys_DECRYPT(USER_PASSWORD)={1} and isdel=0 and isagree=1 and enable=1", username, password);
                if (getuser == null || getuser.Count() != 1)
                {
                    throw new ArgumentException("اسم المستخدم او كلمة المرور غير صحيح");
                }
                return await getuser.FirstOrDefaultAsync();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<SysUserVw>> GetAllFromView(Expression<Func<SysUserVw, bool>> expression)
        {
            return await context.Set<SysUserVw>().Where(expression).AsNoTracking().ToListAsync();
        }
    }
}
