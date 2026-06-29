using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;

using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysSystemService : IGenericQueryService<SysSystemDto, SysSystem>
    {
        Task<IResult<SysSystemDto>> Add(SysSystemDto entity, CancellationToken cancellationToken = default);

        Task<IResult> Remove(int Id, CancellationToken cancellationToken = default);
        Task<IResult<SysSystemDto>> Update(SysSystemDto entity, CancellationToken cancellationToken = default);
        Task<IResult> ChangeActive(SysSystemDto entity, CancellationToken cancellationToken = default);

        Task<IResult<IEnumerable<MainListDto>>> GetMainList(long userId, int sysId, int cmdType);
        Task<IResult<IEnumerable<SubListDto>>> GetSubList(long userId, int sysId, int cmdType, int parent);
        Task<IResult<IEnumerable<SysBranchVw>>> GetSysBranchVw();
       

        Task<IResult<IEnumerable<SysTasksVwDto>>> GetTasksByUser(long userId);
        Task<IResult<IEnumerable<ScreenSearchDto>>> SearchScreens(string name);

        Task<IResult<List<MainListDto>>> GetUserScreens(long userId, int sysId,int GroupId);
    }
}
