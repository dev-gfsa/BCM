using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories.Main;

using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysSystemRepository : GenericRepository<SysSystem>, ISysSystemRepository
    {
        private readonly ApplicationDbContext context;


        public SysSystemRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<MainListDto>> GetMainList(long userId, int sysId, int cmdType)
        {
            var r = context.Set<MainListDto>().FromSqlRaw($"exec SYS_USER_SP @cmdType={cmdType}, @User_id={userId}, @system_id={sysId}").AsEnumerable().ToList();

            return r;


        }

        public async Task<IEnumerable<ScreenSearchDto>> SearchScreen(string name, int groupId, int language)
        {


            var result = context.SysScreens
    .Join(context.SysSystems,
        screen => screen.SystemId,
        system => system.SystemId,
        (screen, system) => new { Screen = screen, System = system })
    .Where(joinResult => joinResult.System.Isdel == false &&
        (joinResult.Screen.ScreenName.Contains(name) || joinResult.Screen.ScreenName2.Contains(name)) &&
        joinResult.Screen.Isdel == false &&
        context.SysScreenInstalleds
            .Where(installed => installed.IsDeleted == false)
            .Select(installed => installed.ScreenId)
            .Contains(joinResult.Screen.ScreenId) &&
        joinResult.Screen.ScreenUrl != "#" &&
        context.SysScreenPermissions
            .Where(permission => permission.GroupId == groupId && permission.ScreenShow == true)
            .Select(permission => permission.ScreenId)
            .Contains(joinResult.Screen.ScreenId))
    .Select(joinResult => new ScreenSearchDto
    {
        ScreenName = language == 1 ? joinResult.Screen.ScreenName : joinResult.Screen.ScreenName2,
        ScreenName2 = joinResult.Screen.ScreenName2,
        ScreenId = joinResult.Screen.ScreenId,
        Folder = joinResult.System.Folder,
        ScreenUrl = joinResult.Screen.ScreenUrl,
        IsCore = joinResult.Screen.IsCore
    })
    .ToList();


            return result;

        }

        public async Task<List<MainListDto>> GetUserScreens(long userId, int sysId,int groupid)
        {
            // Fetch user group IDs from SysUsers
            var userGroups = await context.SysUsers
                .Where(u => u.UserId == userId)
                .Select(u => u.GroupsId)
                .FirstOrDefaultAsync();

            //// Split the group IDs into a list
            //var groupIds = userGroups.Split(',')
            //    .Select(int.Parse)
            //    .ToList();

            var screens = await context.SysScreens
                .Join(context.SysScreenPermissions,
                    screen => screen.ScreenId,
                    permission => permission.ScreenId,
                    (screen, permission) => new { screen, permission })
                .Join(context.SysSystems,
                    screenPermission => screenPermission.screen.SystemId,
                    system => system.SystemId,
                    (screenPermission, system) => new MainListDto
                    {
                        Icon_Css = screenPermission.screen.IconCss,
                        Color_Css = screenPermission.screen.ColorCss,
                        SCREEN_ID = screenPermission.screen.ScreenId,
                        SCREEN_NAME = screenPermission.screen.ScreenName,
                        SCREEN_NAME2 = screenPermission.screen.ScreenName2,
                        ISDEL = screenPermission.screen.Isdel,
                        System_Id = screenPermission.screen.SystemId,
                        Parent_Id = screenPermission.screen.ParentId,
                        Sort_no = screenPermission.screen.SortNo,
                        SCREEN_URL = screenPermission.screen.ScreenUrl,
                        PRIVE_ID = screenPermission.permission.PriveId,
                        USER_ID = screenPermission.permission.UserId,
                        SCREEN_SHOW = screenPermission.permission.ScreenShow,
                        SCREEN_ADD = screenPermission.permission.ScreenAdd,
                        SCREEN_EDIT = screenPermission.permission.ScreenEdit,
                        SCREEN_DELETE = screenPermission.permission.ScreenDelete,
                        SCREEN_PRINT = screenPermission.permission.ScreenPrint,
                        GroupID = screenPermission.permission.GroupId,
                        Cnt = context.SysScreens
                            .Where(s => s.ParentId == screenPermission.screen.ScreenId && s.Isdel == false && s.ParentId != s.ScreenId)
                            .Count(),
                        Folder = system.Folder,
                        URL = screenPermission.screen.Url,
                        IsCore = screenPermission.screen.IsCore,
                        SubScreens = new List<SubListDto>()
                    })
                .Where(sp => sp.GroupID==groupid
                             && sp.SCREEN_SHOW == true
                             && sp.Parent_Id == sp.SCREEN_ID
                             && sp.ISDEL == false
                && sp.System_Id == sysId)
                .Where(sp => context.SysScreenInstalleds
                             .Where(si => si.IsDeleted == false)
                             .Select(si => si.ScreenId)
                             .Contains(sp.SCREEN_ID))
                .OrderBy(sp => sp.Sort_no)
                .ToListAsync();

            foreach (var screen in screens)
            {
                screen.SubScreens = await context.SysScreens
                    .Join(context.SysScreenPermissions,
                        subscreen => subscreen.ScreenId,
                        permission => permission.ScreenId,
                        (subscreen, permission) => new { subscreen, permission })
                    .Join(context.SysSystems,
                        subscreenPermission => subscreenPermission.subscreen.SystemId,
                        system => system.SystemId,
                        (subscreenPermission, system) => new SubListDto
                        {
                            Icon_Css = subscreenPermission.subscreen.IconCss,
                            SCREEN_ID = subscreenPermission.subscreen.ScreenId,
                            SCREEN_NAME = subscreenPermission.subscreen.ScreenName,
                            SCREEN_NAME2 = subscreenPermission.subscreen.ScreenName2,
                            ISDEL = subscreenPermission.subscreen.Isdel,
                            System_Id = subscreenPermission.subscreen.SystemId,
                            Parent_Id = subscreenPermission.subscreen.ParentId,
                            Sort_no = subscreenPermission.subscreen.SortNo,
                            SCREEN_URL = subscreenPermission.subscreen.ScreenUrl,
                            PRIVE_ID = subscreenPermission.permission.PriveId,
                            USER_ID = subscreenPermission.permission.UserId,
                            SCREEN_SHOW = subscreenPermission.permission.ScreenShow,
                            SCREEN_ADD = subscreenPermission.permission.ScreenAdd,
                            SCREEN_EDIT = subscreenPermission.permission.ScreenEdit,
                            SCREEN_DELETE = subscreenPermission.permission.ScreenDelete,
                            SCREEN_PRINT = subscreenPermission.permission.ScreenPrint,
                            GroupID = subscreenPermission.permission.GroupId,
                            Cnt = context.SysScreens
                                .Where(s => s.ParentId == subscreenPermission.subscreen.ScreenId && s.Isdel == false && s.ParentId != s.ScreenId)
                                .Count(),
                            Folder = system.Folder,
                            URL = subscreenPermission.subscreen.ScreenUrl.StartsWith("/") ? subscreenPermission.subscreen.ScreenUrl : (system.Folder + "/" + subscreenPermission.subscreen.ScreenUrl),
                            IsCore = subscreenPermission.subscreen.IsCore
                        })
                    .Where(sp => sp.GroupID== groupid
                                 && sp.SCREEN_SHOW == true
                                 && sp.ISDEL == false
                                 && sp.System_Id == sysId
                                 && sp.Parent_Id == screen.SCREEN_ID
                                 && sp.Parent_Id != sp.SCREEN_ID)
                    .Where(sp => context.SysScreenInstalleds
                                 .Where(si => si.IsDeleted == false)
                                 .Select(si => si.ScreenId)
                                 .Contains(sp.SCREEN_ID))
                    .OrderBy(sp => sp.Sort_no)
                    .ToListAsync();
            }
            return screens;

        }

        public async Task<IEnumerable<SubListDto>> GetSubList(long userId, int sysId, int cmdType, int parent)
        {

            var r = context.Set<SubListDto>().FromSqlRaw($"exec SYS_USER_SP @cmdType={cmdType}, @User_id={userId}, @system_id={sysId}, @parent_id={parent}").AsEnumerable().ToList();

            return r;

        }

        public async Task<IEnumerable<SysBranchVw>> GetSysBranchVw()
        {
            return await context.SysBranchVws.ToListAsync();
        }

        
        public async Task<IEnumerable<SysTasksVw>> GetTasksByUser(long userId)
        {
            DateTime curDate = DateTime.Now; // Assuming you have the current date value

            var tasks = await context.SysTasksVws
                .Where(t => t.StatusId != 4 && t.StatusId != 5 && t.StatusId != 6
                    && t.AssigneeToUserId != null
                    && t.Isdel == false)

                .OrderBy(t => t.Priority)
                .ToListAsync();

            return tasks;
        }
    }
}
