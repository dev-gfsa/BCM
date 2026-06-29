using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysScreenPermissionRepository : GenericRepository<SysScreenPermission>, ISysScreenPermissionRepository
    {
        private readonly ApplicationDbContext context;

        public SysScreenPermissionRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<SysScreenPermission> GetByScreenAndGroup(long screenId, int groupId)
        {

            return await context.SysScreenPermissions.Where(s => s.ScreenId == screenId && s.GroupId == groupId).AsNoTracking().SingleAsync();
        }
    }
}
