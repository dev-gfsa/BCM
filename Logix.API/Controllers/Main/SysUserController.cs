using System.Globalization;
using Logix.API.Controllers.Main;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;


namespace Logix.MVC.LogixAPIs.Main
{
    public class SysUserController : BaseMainApiController
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMainServiceManager mainServiceManager;


     
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IApiDDLHelper ddlHelper;
        private readonly IDDListHelper listHelper;
        private readonly IBCMFrameworkServiceManager frameworkServiceManager;
        private readonly int _permissionId = 49;

        public SysUserController(IMainServiceManager mainServiceManager,
            IMainRepositoryManager _mainRepositoryManager,

            
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session,
            ISysConfigurationHelper configurationHelper,
            IApiDDLHelper ddlHelper,
            IDDListHelper listHelper,
             IBCMFrameworkServiceManager _frameworkServiceManager)
        {
            this._mainRepositoryManager = _mainRepositoryManager;
            this.mainServiceManager = mainServiceManager;

           
            this.permission = permission;
            this.session = session;
            this.localization = localization;
            this.configurationHelper = configurationHelper;
            this.ddlHelper = ddlHelper;
            this.listHelper = listHelper;
            this.frameworkServiceManager = _frameworkServiceManager;
        }

        #region ============================ Search & Get ===============================

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysUserFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysUserService.GetAllVW(u => u.Isdel == false

                && (filter.Enable == null || (u.Enable != null && u.Enable == filter.Enable))
                && (string.IsNullOrEmpty(filter.GroupsId) || (!string.IsNullOrEmpty(u.GroupsId) && u.GroupsId.Equals(filter.GroupsId)))
                && (string.IsNullOrEmpty(filter.UserFullname) || (!string.IsNullOrEmpty(u.UserFullname) && u.UserFullname.Contains(filter.UserFullname)))
                && (string.IsNullOrEmpty(filter.EmpCode) || (!string.IsNullOrEmpty(u.EmpCode) && u.EmpCode.Equals(filter.EmpCode)))

                && (string.IsNullOrEmpty(filter.UserName) || (!string.IsNullOrEmpty(u.UserName) && u.UserName.Contains(filter.UserName)))
                );
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();



                    var final = res.ToList();
                    List<SysUserFilterDto> results = new List<SysUserFilterDto>();
                    foreach (var item in final)
                    {


                        //string lastLgn = "";
                        //if (item.LastLogin != null)
                        //{
                        //    DateTime currentDate = DateTime.Now;
                        //    // difference between dates
                        //    TimeSpan difference = currentDate - item.LastLogin.Value;


                        //    lastLgn = $"{difference.Days} يوم - {difference.Hours} ساعة - {difference.Minutes} دقيقة";
                        //}
                        SysUserFilterDto result = new SysUserFilterDto()
                        {
                            Id = item.UserId,
                            UserFullname = item.UserFullname,
                            Email = item.UserEmail,
                            UserName = item.UserName,

                            Enable = item.Enable,
                            GroupsId = item.GroupsId,
                            GroupName = item.GroupName,
                            //lastLogin = lastLgn
                        };
                        results.Add(result);
                    }
                    return Ok(await Result<List<SysUserFilterDto>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysUsersController, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<SysUserFilterDto> filter)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                var items = await mainServiceManager.SysUserService.GetAllVW(u =>
                    u.Isdel == false &&

                       (filter.Filter.Enable == null || (u.Enable != null && u.Enable == filter.Filter.Enable)) &&
                        (string.IsNullOrEmpty(filter.Filter.GroupsId) || (!string.IsNullOrEmpty(u.GroupsId) && u.GroupsId.Equals(filter.Filter.GroupsId))) &&
                        (string.IsNullOrEmpty(filter.Filter.UserFullname) || (!string.IsNullOrEmpty(u.UserFullname) && u.UserFullname.Contains(filter.Filter.UserFullname))) &&
                        (string.IsNullOrEmpty(filter.Filter.EmpCode) || (!string.IsNullOrEmpty(u.EmpCode) && u.EmpCode.Equals(filter.Filter.EmpCode))) &&
                          (string.IsNullOrEmpty(filter.Filter.UserName) || (!string.IsNullOrEmpty(u.UserName) && u.UserName.Contains(filter.Filter.UserName)))
                             );
                //var items = await mainServiceManager.SysUserService.GetAllVW(u => u.Isdel == false);

                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();



                    var final = res.ToList();
                    List<SysUserFilterDto> results = new List<SysUserFilterDto>();
                    foreach (var item in final)
                    {


                        string lastLgn = "";
                        if (item.LastLogin != null)
                        {
                            DateTime currentDate = DateTime.Now;
                            // difference between dates
                            TimeSpan difference = currentDate - item.LastLogin.Value;

                            // difference in days, hours and minutes
                            lastLgn = $"{difference.Days} يوم - {difference.Hours} ساعة - {difference.Minutes} دقيقة";
                        }
                        SysUserFilterDto result = new SysUserFilterDto()
                        {
                            Id = item.UserId,
                            UserFullname = item.UserFullname,
                            Email = item.UserEmail,
                            UserName = item.UserName,
                            Enable = item.Enable,
                            GroupsId = item.GroupsId,
                            GroupName = item.GroupName,
                            lastLogin = lastLgn
                        };
                        results.Add(result);
                    }



                    IResult<IEnumerable<SysUserFilterDto>> result1 = new Result<IEnumerable<SysUserFilterDto>>
                    {
                        Data = results.Skip(filter.Skip).Take(filter.Take),
                        RowCount = results.Count(),
                        Status = items.Status,
                        Succeeded = items.Succeeded,
                    };
                    //return Ok(await Result<List<SysUserFilterDto>>.SuccessAsync(final));
                    return Ok(result1);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }
                var item = await mainServiceManager.SysUserService.GetForUpdate<SysUserEditDto>(id);
                item.Data.StringUserPassword = await _mainRepositoryManager.StoredProceduresRepository.GetDecryptUserPassword(id);

                if (item.Data.EmpId > 0)
                {
                    var getEmp = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Id == item.Data.EmpId && e.IsDeleted == false);
                    if (getEmp.Succeeded && getEmp.Data != null)
                    {
                        item.Data.EmpId = getEmp.Data.Id;
                    }
                }

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysUsersController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Changepassword")]
        public async Task<IActionResult> Changepassword(ChangepasswordDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await mainServiceManager.SysUserService.GetForUpdate<SysUserEditDto>(session.UserId);
                item.Data.StringUserPassword = await _mainRepositoryManager.StoredProceduresRepository.GetDecryptUserPassword(session.UserId);

                if (item.Data.StringUserPassword != obj.oldPassword)
                {
                    return Ok(await Result.FailAsync("كلمة المرور القديمة غير صحيححة"));

                }
                item.Data.StringUserPassword = obj.newPassword;

                var update = await mainServiceManager.SysUserService.Update(item.Data);
                return Ok(update);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        //[HttpGet("GetLoginTime")]
        //public async Task<IActionResult> GetLoginTime(long id)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(25, PermissionType.Show);
        //         if (!chk && true)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (id <= 0)
        //        {
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
        //        }
        //        var item = await mainServiceManager.SysUserService.GetForUpdate<SysUserEditDto>(id);

        //        string empCode = "";
        //        if (item.Data.EmpId > 0)
        //        {
        //            var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(e => e.Id == item.Data.EmpId && e.IsDeleted == false);
        //            if (getEmp.Succeeded && getEmp.Data != null)
        //            {
        //                empCode = getEmp.Data.EmpId ?? "";
        //            }
        //        }

        //        SysUserLoginTimeDto obj = new SysUserLoginTimeDto
        //        {
        //            Id = item.Data.Id,
        //            Ips = item.Data.Ips,
        //            TimeFrom = item.Data.TimeFrom.ToString(),
        //            TimeTo = item.Data.TimeTo.ToString(),
        //            UserName = item.Data.UserName,
        //            EmpCode = empCode
        //        };

        //        return Ok(await Result<SysUserLoginTimeDto>.SuccessAsync(obj));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysUsersController, MESSAGE: {ex.Message}"));
        //    }
        //}

        ////[HttpGet("GetUserNameAndCode")]
        ////public async Task<IActionResult> GetUserNameAndCode(long id)
        ////{
        ////    try
        ////    {
        ////        var chk = await permission.HasPermission(25, PermissionType.Show);
        ////         if (!chk && true)
        ////            return Ok(await Result.AccessDenied("AccessDenied"));

        ////        if (id <= 0)
        ////        {
        ////            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
        ////        }
        ////        var item = await mainServiceManager.SysUserService.GetForUpdate<SysUserEditDto>(id);

        ////        string empCode = "";
        ////        if (item.Data.EmpId > 0)
        ////        {
        ////            var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(e => e.Id == item.Data.EmpId && e.IsDeleted == false);
        ////            if (getEmp.Succeeded && getEmp.Data != null)
        ////            {
        ////                empCode = getEmp.Data.EmpId ?? "";
        ////            }
        ////        }

        ////        UserNameAndEmpCodeDto obj = new UserNameAndEmpCodeDto
        ////        {
        ////            UserId = item.Data.Id,
        ////            UserName = item.Data.UserName,
        ////            EmpCode = empCode
        ////        };

        ////        return Ok(await Result<UserNameAndEmpCodeDto>.SuccessAsync(obj));
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        return Ok(await Result.FailAsync($"====== Exp in GetUserNameAndCode SysUsersController, MESSAGE: {ex.Message}"));
        ////    }
        ////}

        ////[HttpGet("GetScreenProperties")]
        ////public async Task<IActionResult> GetScreenProperties(long screenId, long userId)
        ////{
        ////    try
        ////    {
        ////        List<SysPropertyVM> result = new List<SysPropertyVM>();
        ////        var getProperty = await mainServiceManager.SysScreenPropertyService.GetAll(
        ////            p => p.IsDeleted == false
        ////            && screenId == 0 || p.ScreenId == screenId
        ////            );

        ////        if (getProperty.Succeeded)
        ////        {
        ////            foreach (var item in getProperty.Data)
        ////            {
        ////                var getPermissionProperty = await mainServiceManager.SysScreenPermissionPropertyService.GetOne(p => p.IsDeleted == false & p.PropertyId == item.Id && p.UserId == userId);
        ////                if (getPermissionProperty.Succeeded)
        ////                {
        ////                    SysPropertyVM obj = new SysPropertyVM
        ////                    {
        ////                        PermissionId = getPermissionProperty.Data.Id,
        ////                        PropertyId = item.Id,
        ////                        PropertyName = item.PropertyName,
        ////                        Allow = getPermissionProperty.Data.Allow,
        ////                        Value = getPermissionProperty.Data.Value
        ////                    };
        ////                    result.Add(obj);
        ////                }
        ////            }
        ////        }

        ////        return Ok(await Result<List<SysPropertyVM>>.SuccessAsync(result));
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        return Ok(await Result.FailAsync($"====== Exp in GetScreenProperties SysUsersController, MESSAGE: {ex.Message}"));
        ////    }
        ////}

        ////[HttpGet("Package")]
        ////public async Task<ActionResult> Package()
        ////{
        ////    try
        ////    {
        ////        var chk = await permission.HasPermission(25, PermissionType.Show);
        ////         if (!chk && true)
        ////            return Ok(await Result.AccessDenied("AccessDenied"));

        ////        var items = await mainServiceManager.SysPackagesPropertyValueService.GetAll(p => p.IsDeleted == false);
        ////        if (items.Succeeded)
        ////        {
        ////            var res = items.Data;

        ////            List<PackageVM> results = new List<PackageVM>();
        ////            foreach (var item in res)
        ////            {
        ////                switch (item.PropertyId)
        ////                {
        ////                    case 1:
        ////                        results.Add(new PackageVM { Proprty = "عدد المستخدمين التشغليين", Quantity = Convert.ToInt64(item.PropertyValue), Used = await GetCountEnableUser(1) });
        ////                        break;
        ////                    case 2:
        ////                        results.Add(new PackageVM { Proprty = "عدد الفروع", Quantity = Convert.ToInt64(item.PropertyValue), Used = await GetCountBranch() });
        ////                        break;
        ////                    case 3:
        ////                        results.Add(new PackageVM { Proprty = "عدد نقاط البيع اون لاين", Quantity = Convert.ToInt64(item.PropertyValue), Used = await GetCountPOS(1) });
        ////                        break;
        ////                    case 4:
        ////                        results.Add(new PackageVM { Proprty = "عدد نقاط البيع اوفلاين", Quantity = Convert.ToInt64(item.PropertyValue), Used = await GetCountPOS(2) });
        ////                        break;
        ////                    case 5:
        ////                        results.Add(new PackageVM { Proprty = "عدد المستخدمين الذاتيين", Quantity = Convert.ToInt64(item.PropertyValue), Used = await GetCountEnableUser(2) });
        ////                        break;
        ////                }
        ////            }
        ////            return Ok(await Result<List<PackageVM>>.SuccessAsync(results));
        ////        }
        ////        return Ok(items);
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        return Ok(await Result.FailAsync($"====== Exp in Package SysUsersController, MESSAGE: {ex.Message}"));
        ////    }
        ////}

        ////[HttpGet("GetPackageId")]
        ////public async Task<ActionResult> GetPackageId()
        ////{
        ////    try
        ////    {
        ////        var packageId = await mainServiceManager.SysUserService.GetPackageId();
        ////        return Ok(packageId);
        ////    }
        ////    catch
        ////    {
        ////        return Ok(await Result<long>.SuccessAsync(0));
        ////    }
        ////}

        //[HttpGet("GetEmpByEmail")]
        //public async Task<IActionResult> GetEmpByEmail(long id)
        //{
        //    try
        //    {
        //        throw new NotImplementedException();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysUsersController, MESSAGE: {ex.Message}"));
        //    }
        //}
        //#endregion ============================ End =======================================


        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }

        #region ========================== Basic Actions ================================
        [HttpPost("Add")]
        public async Task<ActionResult> Add([FromForm] SysUserAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var chkemail = await mainServiceManager.SysUserService.GetOne(e => e.UserId, e => e.Isdel == false && e.UserEmail.Equals(obj.Email));
                if (chkemail.Data != null && chkemail.Data > 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("EmailExists")}", 10));
                }

                //check if username is already exist
                var chkUserName = await mainServiceManager.SysUserService.GetAll(u => u.UserId, u => u.Isdel == false && u.UserName.Equals(obj.UserName));
                if (chkUserName.Succeeded)
                {
                    if (chkUserName.Data.Any())
                        return Ok(await Result.FailAsync($"{localization.GetMessagesResource("UserNameExists")}", 11));

                    //check if emp code is correct
                    var chkEmpCode = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Id, e => e.IsDeleted == false && e.Id == obj.EmpId);
                    if (chkEmpCode.Succeeded)
                    {
                        if (chkEmpCode.Data != null && chkEmpCode.Data > 0)
                        {

                            var getEmpName = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Name, e => e.Id == obj.EmpId);
                            if (getEmpName.Succeeded)
                                obj.UserFullname = getEmpName.Data;
                        }
                        else
                            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));

                        var add = await mainServiceManager.SysUserService.Add(obj);
                        return Ok(add);
                    }
                    else
                        return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));
                }
                else
                    return Ok(await Result.FailAsync(chkUserName.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        //[HttpPost("AddActive")]
        //public async Task<ActionResult> AddActive(SysUserDto obj)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(25, PermissionType.Add);
        //         if (!chk && true)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        //check emp
        //        var chkEmp = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id, e => e.Email == obj.Email && e.IsDeleted == false);
        //        if (chkEmp.Succeeded)
        //        {
        //            if (chkEmp.Data > 0)
        //            {
        //                return Ok(await Result.FailAsync(" هذا الموظف موجود مسبقا"));
        //            }
        //            else
        //            {
        //                //add new employee
        //                InvestEmployeeDto newEmp = new InvestEmployeeDto
        //                {
        //                    EmpName = obj.UserFullname,
        //                    Email = obj.Email,
        //                    StatusId = 10,
        //                    BranchId = 1
        //                };
        //                var addNewEmp = await mainServiceManager.InvestEmployeeService.Add(newEmp);
        //                if (addNewEmp.Succeeded)
        //                {
        //                    obj.EmpId = Convert.ToInt32(addNewEmp.Data.Id);
        //                }
        //            }

        //            //check if username is already exist
        //            var chkUserName = await mainServiceManager.SysUserService.GetAll(u => u.Id, u => u.Isdel == false && u.UserName.Equals(obj.UserName));
        //            if (chkUserName.Succeeded)
        //            {
        //                if (chkUserName.Data.Any())
        //                    return Ok(await Result.FailAsync("اسم المستخدم موجود مسبقا"));

        //                //var add = await mainServiceManager.SysUserService.Add(obj);
        //                return Ok(/*add*/);

        //            }
        //            else
        //                return Ok(await Result.FailAsync(chkUserName.Status.message));
        //        }
        //        else
        //            return Ok(await Result.FailAsync(chkEmp.Status.message));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Add SysUsersController, MESSAGE: {ex.Message}"));
        //    }
        //}

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit([FromForm] SysUserEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var chkemail = await mainServiceManager.SysUserService.GetOne(e => e.UserId, e => e.Isdel == false && e.UserEmail.Equals(obj.UserEmail)&& e.UserId != obj.UserId);
                if (chkemail.Data != null && chkemail.Data > 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("EmailExists")}", 10));
                }

                var ckusername = await mainServiceManager.SysUserService.GetOne(e => e.UserId, e => e.Isdel == false && e.UserName.Equals(obj.UserName)&& e.UserId != obj.UserId);
                if (ckusername.Data != null && ckusername.Data > 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("UserNameExists")}", 11));
                }

                //check if emp code is correct
                var chkEmpCode = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Id, e => e.IsDeleted == false && e.Id == obj.EmpId);
                if (chkEmpCode.Succeeded)
                {
                    if (chkEmpCode.Data != null && chkEmpCode.Data > 0)
                    {

                        var getEmpName = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Name, e => e.Id == obj.EmpId);
                        if (getEmpName.Succeeded)
                            obj.UserFullname = getEmpName.Data;



                        var update = await mainServiceManager.SysUserService.Update(obj);
                        return Ok(update);
                    }
                    else
                        return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));
                }
                else
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysUsersController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("UpdetProfile")]
        public async Task<ActionResult> UpdetProfile([FromForm] SysUserEditprofilDto obj)
        {
            try
            {
               
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var chkemail = await mainServiceManager.SysUserService.GetOne(e => e.UserId, e => e.Isdel == false && e.UserEmail == obj.UserEmail && e.UserId != obj.Id);
                if (chkemail.Data != null && chkemail.Data > 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("EmailExists")}", 10));
                }

                var ckusername = await mainServiceManager.SysUserService.GetOne(e => e.UserId, e => e.Isdel == false && e.UserName.Equals(obj.UserName) && e.UserId != obj.Id);
                if (ckusername.Data != null && ckusername.Data > 0)
                {
                    return Ok(await Result.FailAsync(localization.GetMessagesResource("UserNameExists"), 11));
                }

                //check if emp code is correct
                var chkEmpCode = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Id, e => e.IsDeleted == false && e.Id == obj.EmpId);
                if (chkEmpCode.Succeeded)
                {
                    if (chkEmpCode.Data != null && chkEmpCode.Data > 0)
                    {

                        var getEmpName = await frameworkServiceManager.BcmEmployeeService.GetOne(e => e.Name, e => e.Id == obj.EmpId);
                        if (getEmpName.Succeeded)
                            obj.UserFullname = getEmpName.Data;



                        var update = await mainServiceManager.SysUserService.UpdetProfile(obj);
                        return Ok(update);
                    }
                    else
                        return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));
                }
                else
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("Employeeisnotemployees")}", 12));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("DELETE")]
        public async Task<IActionResult> DELETE(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                if (id == 1)
                    return Ok(await Result.FailAsync($"{localization.GetMainResource("UserNotDeletable")}"));

                var delete = await mainServiceManager.SysUserService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        //[HttpPost("UpdateLoginTime")]
        //public async Task<ActionResult> UpdateLoginTime(SysUserLoginTimeDto obj)
        //{
        //    try
        //    {
        //        //var chk = await permission.HasPermission(25, PermissionType.Edit);
        //        // if (!chk && true)
        //        //    return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        var update = await mainServiceManager.SysUserService.UpdateUserLoginTime(obj);
        //        return Ok(update);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in LoginTime SysUsersController, MESSAGE: {ex.Message}"));
        //    }
        //}

        [HttpDelete("DeleteProperty")]
        public async Task<IActionResult> DeleteProperty(long id)
        {
            try
            {
                //var chk = await permission.HasPermission(25, PermissionType.Delete);
                // if (!chk && true)
                //    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await mainServiceManager.SysScreenPermissionPropertyService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysUsersController, MESSAGE: {ex.Message}"));
            }
        }
        #endregion ============================ End =======================================


        #region ========================= Additional Actions ============================
        [HttpPost("ChkHasActvDirectory")]
        public async Task<ActionResult> ChkHasActvDirectory()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var result = await configurationHelper.GetValue(168, session.FacilityId);
                return Ok(await Result<string>.SuccessAsync(result));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in ChkHasActvDirectory SysUsersController, MESSAGE: {ex.Message}"));
            }
        }

        //[HttpPost("GetBranches")]
        //public async Task<IActionResult> GetBranches()
        //{
        //    try
        //    {
        //        var branches = await mainServiceManager.InvestBranchService.GetAll(b => b.Isdel == false);
        //        if (branches.Succeeded)
        //        {
        //            List<BranchesVM> list = new List<BranchesVM>();
        //            foreach (var item in branches.Data)
        //            {
        //                var sysgroupVM = new BranchesVM { BranchId = item.BranchId, BraName = session.Language == 1 ? item.BraName : item.BraName2 };
        //                list.Add(sysgroupVM);
        //            }
        //            return Ok(await Result<List<BranchesVM>>.SuccessAsync(list));
        //        }
        //        return Ok(branches);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetSysGroups SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
        //    }
        //}
        #endregion ============================ End =======================================



        //#region ============================= DDL ===================================

        //[HttpGet("DDLCustomerGroups")]
        //public async Task<IActionResult> DDLCustomerGroups()
        //{
        //    try
        //    {
        //        //var list = new SelectList(new List<DDListItem<SysTable>>());
        //        var list = await ddlHelper.GetAnyLis<SysCustomerGroup, int>(g => g.CusTypeId == 2 && g.IsDeleted == false, "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}

        //[HttpGet("DDLUsers")]
        //public async Task<IActionResult> DDLUsers()
        //{
        //    try
        //    {
        //        //var list = await ddlHelper.GetAnyLis<SysUser, long>(u => u.IsDeleted == false, "Id", "UserName" + "|" + "UserFullname");

        //        var users = await mainServiceManager.SysUserService.GetAll(u => u.IsDeleted == false);
        //        var list = listHelper.GetFromList<long>(users.Data.Select(s => new DDListItem<long> { Name = s.UserName + " | " + s.UserFullname, Value = s.Id }), hasDefault: false);

        //        return Ok(await Result<SelectList>.SuccessAsync(list));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}

        #endregion ============================ End ====================================
    }
}

