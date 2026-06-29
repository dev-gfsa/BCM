using Logix.Application.DTOs.Main;

using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysSystemRepository : IGenericRepository<SysSystem>
    {
        Task<IEnumerable<MainListDto>> GetMainList(long userId, int sysId, int cmdType);
        Task<IEnumerable<SubListDto>> GetSubList(long userId, int sysId, int cmdType, int parent);
        Task<IEnumerable<SysBranchVw>> GetSysBranchVw();
       

        Task<IEnumerable<SysTasksVw>> GetTasksByUser(long userId);
        Task<IEnumerable<ScreenSearchDto>> SearchScreen(string name, int groupId, int language);

        Task<List<MainListDto>> GetUserScreens(long userId, int sysId,int groupid);
    }
}
