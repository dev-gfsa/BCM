using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysScreenPermissionRepository : IGenericRepository<SysScreenPermission>
    {
        Task<SysScreenPermission> GetByScreenAndGroup(long screenId, int groupId);
    }
}
