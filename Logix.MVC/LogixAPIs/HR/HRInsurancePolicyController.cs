using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.HR;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.MVC.LogixAPIs.HR
{
    public class HRInsurancePolicyController : BaseHrApiController
        {
            private readonly IMainServiceManager mainServiceManager;
            private readonly IAccServiceManager accServiceManager;
            private readonly IPermissionHelper permission;
            private readonly IDDListHelper listHelper;
            private readonly ISessionHelper session;
            private readonly ILocalizationService localization;
            private readonly IHrServiceManager hrServiceManager;
            private readonly IHrArchiveFilesDetailService hrArchiveFilesDetailService;

            public HRInsurancePolicyController(IMainServiceManager mainServiceManager,
                IPermissionHelper permission,
                IDDListHelper listHelper,
                ILocalizationService localization,
                ISessionHelper session,
                IHrServiceManager hrServiceManager,
                IAccServiceManager accServiceManager,
                IHrArchiveFilesDetailService hrArchiveFilesDetailService
                )
            {
                this.mainServiceManager = mainServiceManager;
                this.permission = permission;
                this.listHelper = listHelper;
                this.session = session;
                this.localization = localization;
                this.hrServiceManager = hrServiceManager;
                this.accServiceManager = accServiceManager;
                this.hrArchiveFilesDetailService = hrArchiveFilesDetailService;
            }
            [NonAction]
            private void setErrors()
            {
                var errors = new ErrorsHelper(ModelState);
            }
            [HttpGet("GetAll")]
            public async Task<IActionResult> GetAll()
            {
                //var chk = await permission.HasPermission(1478, PermissionType.Show);
                //if (!chk)
                //{
                //    return Ok(await Result.AccessDenied("AccessDenied"));
                //}

                try
                {
                    var items = await hrServiceManager.HrInsurancePolicyService.GetAll(e => e.IsDeleted == false);
                    if (items.Succeeded)
                    {
                        var res = items.Data.AsQueryable();
                        res = res.OrderBy(e => e.Id);
                        return Ok(await Result<List<HrInsurancePolicyDto>>.SuccessAsync(res.ToList(), items.Status.message));
                    }
                    return Ok(items);
                }
                catch (Exception ex)
                {
                    return Ok(await Result.FailAsync(ex.Message));
                }
            }
           
        [HttpPost("Search")]

        public async Task<IActionResult> Search(HrInsurancefilterPolicyDto filter)
        {
            List<HrInsurancefilterPolicyDto> InsurancePolicyList = new List<HrInsurancefilterPolicyDto>();

            var chk = await permission.HasPermission(1251, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrInsurancePolicyService.GetAll(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (!string.IsNullOrEmpty(filter.Code))
                    {
                        res = res.Where(x => (x.Code != null && x.Code.Contains(filter.Code)));
                    }
                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(x => (x.Name != null && x.Name.Contains(filter.Name)));
                    }
                    if (!String.IsNullOrEmpty(filter.StartDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.StartDate) >= DateHelper.StringToDate1(filter.StartDate));
                    }
                    if (!String.IsNullOrEmpty(filter.EndDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.EndDate) <= DateHelper.StringToDate1(filter.EndDate));
                    }


                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    if (final.Any())
                    {
                        foreach (var item in final)
                        {
                            var newRow = new HrInsurancefilterPolicyDto
                            {
                                Code = item.Code,
                                StartDate = item.StartDate,
                                Name = item.Name,  
                                EndDate = item.EndDate,
                                Note = item.Note,
                              


                            };
                            InsurancePolicyList.Add(newRow);
                        }
                        return Ok(await Result<List<HrInsurancefilterPolicyDto>>.SuccessAsync(InsurancePolicyList, ""));

                    }

                    return Ok(await Result<List<HrInsurancefilterPolicyDto>>.SuccessAsync(InsurancePolicyList, localization.GetResource1("NosearchResult")));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrInsurancePolicyDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1251, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                if (string.IsNullOrEmpty(obj.Code))
                {
                    return Ok(await Result.FailAsync($"{localization.GetHrResource("Code")}"));

                }
                if (string.IsNullOrEmpty(obj.Name))
                {
                    return Ok( Result.FailAsync($"{localization.GetHrResource("Name")}"));

                } 
                if (string.IsNullOrEmpty(obj.StartDate))
                {
                    return Ok( Result.FailAsync($"{localization.GetCommonResource("FromDate")}"));

                }
                if (string.IsNullOrEmpty(obj.EndDate))
                {
                    return Ok( Result.FailAsync($"{localization.GetCommonResource("ToDate")}"));

                }
                if (obj.CompanyId<=0)
                {
                    return Ok( Result.FailAsync($"{localization.GetHrResource("InsuranceCompany")}"));

                }
                var add = await hrServiceManager.HrInsurancePolicyService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRNoteController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(1251, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrInsurancePolicyService.GetOne(x => x.Id == Id);
                if (item.Succeeded)
                {
                    if (item.Data != null)
                    {
                        var result = new HrInsurancePolicyEditDto
                        {
                            Code = item.Data.Code,
                            Name = item.Data.Name,
                           StartDate = item.Data.StartDate,
                           EndDate = item.Data.EndDate,
                           CompanyId = item.Data.CompanyId, 
                           Note = item.Data.Note,
                        };
                        return Ok(await Result<HrInsurancePolicyEditDto>.SuccessAsync(result));
                    }
                }
                return Ok(await Result<HrInsurancePolicyEditDto>.FailAsync(item.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in HRNoteController getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrInsurancePolicyEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1251, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrInsurancePolicyEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                if (string.IsNullOrEmpty(obj.Code))
                {
                    return Ok(await Result.FailAsync($"{localization.GetHrResource("Code")}"));

                }
                if (string.IsNullOrEmpty(obj.Name))
                {
                    return Ok(Result.FailAsync($"{localization.GetHrResource("Name")}"));

                }
                if (string.IsNullOrEmpty(obj.StartDate))
                {
                    return Ok(Result.FailAsync($"{localization.GetCommonResource("FromDate")}"));

                }
                if (string.IsNullOrEmpty(obj.EndDate))
                {
                    return Ok(Result.FailAsync($"{localization.GetCommonResource("ToDate")}"));

                }
                if (obj.CompanyId <= 0)
                {
                    return Ok(Result.FailAsync($"{localization.GetHrResource("InsuranceCompany")}"));

                }
                var update = await hrServiceManager.HrInsurancePolicyService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrInsurancePolicyEditDto>.FailAsync($"====== Exp in Edit HrNoteController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1251, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrInsurancePolicyService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HRNotesController, MESSAGE: {ex.Message}"));
            }
        }
    }
}



        
    

