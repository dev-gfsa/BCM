using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.MVC.LogixAPIs.HR
{
    //  التنقلات
    public class HRTransfersController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;


        public HRTransfersController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization, IApiDDLHelper ddlHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
            this.ddlHelper = ddlHelper;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }

        #region دوال الشاشة الرئيسية 



        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrTransferFilterDto filter)
        {
            var chk = await permission.HasPermission(494, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                List<HrTransferFilterDto> resultList = new List<HrTransferFilterDto>();
                var items = await hrServiceManager.HrTransferService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.EmpId))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode.Equals(filter.EmpId));
                        }
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId==filter.BranchId);
                        }

                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId==filter.DeptId);
                        }

                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location==filter.LocationId);
                        }

                        if (!string.IsNullOrEmpty(filter.FromDate))
                        {
                            res = res.Where(r => r.TransferDate != null && DateHelper.StringToDate1(r.TransferDate) >= DateHelper.StringToDate1(filter.FromDate));
                        }
                        if (!string.IsNullOrEmpty(filter.ToDate))
                        {
                            res = res.Where(r => r.TransferDate != null && DateHelper.StringToDate1(r.TransferDate) <= DateHelper.StringToDate1(filter.ToDate));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrTransferFilterDto
                            {
                                Id = item.Id,
                                EmpName = item.EmpName,
                                EmpId = item.EmpCode,
                                DescisionNumber = item.ResolutionNo,
                                LocationFromName = item.LocationFromName,
                                LocationToName = item.LocationToName,
                                BranchFromName = item.BranchfromName,
                                BranchToName = item.BranchtoName,
                                TransferDate = item.TransferDate,


                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrTransferFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrTransferFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrTransferFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrTransferFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTransferFilterDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrTransferService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR Yearly Allowance DeductionController, MESSAGE: {ex.Message}"));
            }
        }

        #endregion


        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrTransferService.GetOneVW(x=>x.Id== Id);
                if (item.Succeeded)
                {

                    if (item.Data != null)
                    {
                        return Ok(item);

                    }
                    else
                    {
                        return Ok(await Result.FailAsync("الرقم الخاص بالنقل غير موجود"));

                    }
                }
                return Ok(await Result.FailAsync(item.Status.message));

            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTransferEditDto>.FailAsync($"====== Exp in HRTransfersController getById, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrTransferEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrTransferEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrTransferService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTransferEditDto>.FailAsync($"====== Exp in Edit HRDependentsController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrTransferDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid )
                    return Ok(await Result<HrTransferDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                var add = await hrServiceManager.HrTransferService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRYTransferController, MESSAGE: {ex.Message}"));
            }
        }

        #region Transfers All اضافة متعددة 
        [HttpPost("TransfersAllAdd")]
        public async Task<ActionResult> TransfersAllAdd(HrTransfersAllAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrTransfersAllAddDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                var add = await hrServiceManager.HrTransferService.AddMultipleTransfers(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRYTransferController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("TransfersAllSearch")]
        public async Task<IActionResult> TransfersAllSearch(HrTransferSecondFilterDto filter)
        {
            var chk = await permission.HasPermission(494, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if(filter.TransBranchFrom==null || filter.TransBranchFrom <= 0|| filter.TransDepartmentFrom == null || filter.TransDepartmentFrom <= 0||filter.TransBranchFrom==null|| filter.TransBranchFrom<=0)
            {
                return Ok(await Result<HrTransferSecondFilterDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

            }
            try
            {
                var getDeptList = await hrServiceManager.HrTransferService.HRGetchildeDepartmentFn((long)filter.TransDepartmentFrom);
                var DeptList = getDeptList.Data.ToString().Split(',');
                var BranchesList = session.Branches.Split(',');

                List<HrTransferSecondFilterDto> resultList = new List<HrTransferSecondFilterDto>();
                var items = await hrServiceManager.HrEmployeeService.GetAllVW(e => e.IsDeleted == false&&e.Isdel==false&&e.StatusId==1 && BranchesList.Contains(e.BranchId.ToString())&&e.FacilityId==session.FacilityId);
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }

                        if (!string.IsNullOrEmpty(filter.Note))
                        {
                            res = res.Where(c => (c.Note != null && c.Note.Contains(filter.Note)));
                        }
                        if (filter.TransBranchFrom != null && filter.TransBranchFrom > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.TransBranchFrom));
                        }

                        if (filter.TransDepartmentFrom != null && filter.TransDepartmentFrom > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.TransDepartmentFrom)|| DeptList.Contains(c.DeptId.ToString()));
                        }

                        if (filter.TransLocationFrom != null && filter.TransLocationFrom > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.TransLocationFrom));
                        }
                        
                        foreach (var item in res)
                        {
                            var newRecord = new HrTransferSecondFilterDto
                            {
                               Id = item.Id,
                               EmpName = item.EmpName,
                               EmpId = item.EmpId,  
                               BranchFromName=item.BraName,
                               DeptFromName =item.DepName,
                               LocationFromName=item.LocationName,
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrTransferSecondFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrTransferSecondFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrTransferSecondFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrTransferSecondFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTransferSecondFilterDto>.FailAsync(ex.Message));
            }
        }



        #endregion  اضافة نقل مع تغيير الراتب




        #region Add2 




        [HttpPost("TransfersAdd2")]
        public async Task<ActionResult> TransfersAdd2(HrTransfersAdd2Dto obj)
        {
            try
            {
                var chk = await permission.HasPermission(494, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrTransfersAdd2Dto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                var add = await hrServiceManager.HrTransferService.Add2Transfers(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRTransferController in function TransfersAdd2, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("AddAllowanceOrDeduction")]
        public async Task<IActionResult> AddAllowanceOrDeduction(HrAllowanceDeductionExtraVM vM)
        {
            setErrors();
            var chk = await permission.HasPermission(494, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await hrServiceManager.HrAllowanceDeductionService.AddOneEdit(vM);
                return Ok(add);
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpGet("GetEmpDataByEmpId")]
        public async Task<IActionResult> GetEmpDataByEmpId(string? empId)
        {
            setErrors();
            var chk = await permission.HasPermission(494, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(empId))
            {
                return Ok(await Result.SuccessAsync(""));

            }
            try
            {
                var empData = await hrServiceManager.HrTransferService.GetEmpDataByEmpId(empId);
                return Ok(empData);


            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }


        #endregion
    }
}