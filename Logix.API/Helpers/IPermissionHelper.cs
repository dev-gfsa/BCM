using Logix.Application.DTOs.Main;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.API.Helpers
{
    public interface IPermissionHelper
    {
        Task<bool> HasPermission(long screenId, PermissionType permissionType);
        Task<IResult<SysScreenPermissionDto>> ScreenAllTPermission(long screenId);
        Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetSysScreenPermissionProperties(long screenId);
    }
    public class PermissionHelper : IPermissionHelper
    {
        private readonly ISession _session;
        private readonly IMainServiceManager serviceManager;

        public PermissionHelper(IMainServiceManager serviceManager, IHttpContextAccessor httpContextAccessor)
        {
            _session = httpContextAccessor.HttpContext.Session;
            this.serviceManager = serviceManager;
        }



        public async Task<bool> HasPermission(long screenId, PermissionType permissionType)
        {
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    return false;
                }

                if (string.IsNullOrEmpty(user.GroupsId))
                {
                    return false;
                }
                int groupId;
                var hasGroup = int.TryParse(user.GroupsId, out groupId);
                if (!hasGroup || groupId == 0)
                {
                    return false;
                }

                var getPerm = await serviceManager.SysScreenPermissionService.GetByScreenAndGroup(screenId, groupId);
                if (!getPerm.Succeeded)
                {
                    return false;
                }

                switch (permissionType)
                {
                    case PermissionType.Add: return getPerm.Data.ScreenAdd ?? false; break;
                    case PermissionType.Edit: return getPerm.Data.ScreenEdit ?? false; break;
                    case PermissionType.Delete: return getPerm.Data.ScreenDelete ?? false; break;
                    case PermissionType.Show: return getPerm.Data.ScreenShow ?? false; break;
                    case PermissionType.Print: return getPerm.Data.ScreenPrint ?? false; break;
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IResult<SysScreenPermissionDto>> ScreenAllTPermission(long screenId)
        {
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}");
                }

                if (string.IsNullOrEmpty(user.GroupsId))
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}");
                }
                int groupId;
                var hasGroup = int.TryParse(user.GroupsId, out groupId);
                if (!hasGroup || groupId == 0)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId} and group: {groupId}---");
                }

                var getPerm = await serviceManager.SysScreenPermissionService.GetByScreenAndGroup(screenId, groupId);
                if (!getPerm.Succeeded)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId} and group: {groupId}---");
                }

                return getPerm;

            }
            catch (Exception ex)
            {
                return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}, exeption");
            }
        }

        public async Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetSysScreenPermissionProperties(long screenId)
        {
            var user = _session.GetData<SysUser>("user");
            if (user == null)
            {
                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"--- There is no data with this screen {screenId}");
            }

            try
            {
                var result = await serviceManager.SysScreenPermissionPropertyService.GetAllVw(user.UserId, screenId);

                if (result.Succeeded && result.Data != null)
                {
                    return result;
                }

                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"--- No data found for this screen Propertie {screenId}");
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"--- Exception occurred for screen Propertie {screenId}: {ex.Message}");
            }
        }
    }


}



