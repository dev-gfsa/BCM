using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    public class HRDropingOhadEmpController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRDropingOhadEmpController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission, ILocalizationService localization)

        {
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.permission = permission;
            this.localization = localization;

        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpPost("Search")]

        public async Task<IActionResult> Search(HrOhadFilterDto filter)
        {
            List<HrOhadFilterDto> OhadList = new List<HrOhadFilterDto>();

            var chk = await permission.HasPermission(1259, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrOhadService.GetAllVW(e => e.IsDeleted == false && e.TransTypeId == 2);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter.EmpId != null && filter.EmpId > 0)
                    {
                        res = res.Where(x => x.EmpId == filter.EmpId);
                    }
                    if (filter.DeptId != null && filter.DeptId > 0)
                    {
                        res = res.Where(x => x.DeptId == filter.DeptId);
                    }
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(x => x.BranchId == filter.BranchId);
                    }
                    if (filter.Location != null && filter.Location > 0)
                    {
                        res = res.Where(x => x.Location == filter.Location);
                    }


                    res = res.OrderBy(e => e.DeptId);
                    var final = res.ToList();
                    if (final.Any())
                    {
                        foreach (var item in final)
                        {
                            var newRow = new HrOhadFilterDto
                            {
                                EmpId = item.EmpId,
                                BranchId = item.BranchId,
                                OhadId = item.OhdaId,
                                OhadDate = item.OhdaDate,
                                DeptId = item.DeptId,
                                EmpName = item.EmpName,
                                Location = item.Location,
                                Note = item.Note
                               

                            };
                            OhadList.Add(newRow);
                        }
                        return Ok(await Result<List<HrOhadFilterDto>>.SuccessAsync(OhadList, ""));
                    }

                    return Ok(await Result<List<HrOhadFilterDto>>.SuccessAsync(OhadList, localization.GetResource1("NosearchResult")));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpId))
            {
                return Ok(await Result<EmpIdChangedVM>.SuccessAsync("there is no id passed"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.GetOne(i => i.EmpId == EmpId && i.Isdel == false);
                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data != null)
                    {
                        var item = new EmpIdChangedVM
                        {
                            EmpId = checkEmpId.Data.EmpId,
                            EmpName = checkEmpId.Data.EmpName,
                            BankId = checkEmpId.Data.BankId,
                            BranchId = checkEmpId.Data.BranchId,
                            Gender = checkEmpId.Data.Gender,
                            Iban = checkEmpId.Data.Iban,
                            IdNo = checkEmpId.Data.IdNo,
                            NationalityId = checkEmpId.Data.NationalityId,

                        };
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync(item));

                    }
                    else
                    {
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync($"There is No Employee with this Id:  {EmpId}"));

                    }
                }
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpPost("searchohadDetail")]
        public async Task<IActionResult> searchohadDetail(long empId)        

        {
            var chk = await permission.HasPermission(1259, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();

            try
            {
                
                if (empId <= 0)
                {
                    return Ok(await Result<List<object>>.FailAsync(localization.GetResource1("يجب إدخال رقم الموظف")));


                }




                var getDetails = await hrServiceManager.HrOhadDetailService.GetAllVW(x => x.EmpId == empId && x.TransTypeId == 1 && x.IsDeleted == false && x.QtyIn - x.QtyOut > 0);

                if (getDetails == null)
                {
                    return Ok(await Result<List<object>>.FailAsync(localization.GetResource1("   رقم الموظف غير متوفر")));

                }
                var LASTENTITY = getDetails.Data.GroupBy(x => x.ItemId).Select(g => new
                {
                    ItemId = g.Key,
                    ItemName = g.Select(x => x.ItemName).FirstOrDefault(),
                    RemainingQuantity = g.Sum(x => x.QtyIn)-g.Sum(x => x.QtyOut) ,
                    TotalQtyIn = g.Sum(x => x.QtyIn),
                    OhadDate = g.Select(x => x.OhdaDate).FirstOrDefault(),
                    ItemStateId = g.Select(x => x.ItemStateId).FirstOrDefault(),
                    //QuantityReturned= g.Sum(x => x.QtyIn) - g.Sum(x => x.QtyOut),
                    OhadWantDroping =0,
                    Note = ""


                });
                 
                return Ok(await Result<object>.SuccessAsync(LASTENTITY));
                
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrOhadDetailDto>.FailAsync(ex.Message));
            }
        }

        [HttpPost("AddDropOhad")]
        public async Task<IActionResult> AddDropOhad(List<HrOhadDetailAddDto> obj)
        {
            var chk = await permission.HasPermission(1259, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                foreach (var item in obj)
                {

                    if (item.EmpIdTo <= 0)
                    {
                        return Ok(await Result<bool>.FailAsync(localization.GetResource1(" يجب إدخال رقم المستلم")));
                    }
                    if (item.EmpId <= 0)
                    {
                        return Ok(await Result<bool>.FailAsync(localization.GetResource1(" يجب إدخال رقم الموظف")));
                    }
                }

                //var addRes = await hrServiceManager.HrOhadService.AddDropOhad2(obj);
                var addRes = await hrServiceManager.HrOhadService.AddDropOhad2(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);

                }

                else
                {
                    return Ok(await Result<HrOhadDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrOhadDto>.FailAsync(ex.Message));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrOhadEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(172, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                if (obj.EmpId <= 0)
                {
                    return Ok(await Result<List<HrOhadEditDto>>.FailAsync(localization.GetResource1("يجب إدخال رقم الموظف")));


                }
                if (!obj.hrDetails.Any())
                {
                    return Ok(await Result<List<HrOhadEditDto>>.FailAsync(localization.GetResource1("AddItemsInFirst")));

                };
                var addRes = await hrServiceManager.HrOhadService.EditDropOhad(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrCompetenceEditDto>.FailAsync($"{ex.Message}"));
            }
        }


        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long OhadId)
        {
            List<HrOhadDetailMV> ohadDetailsList = new List<HrOhadDetailMV>();
            try
            {
                var chk = await permission.HasPermission(576, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (OhadId <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var ohadData = await hrServiceManager.HrOhadService.GetOneVW(x => x.OhdaId == OhadId&&x.TransTypeId==2&&x.IsDeleted==false);
                if (!ohadData.Succeeded)
                {
                    var EmpID2 = ohadData.Data.EmpId;
                    var newRecord = new HrOhadDetailMV
                    {
                        Code = ohadData.Data.Code,
                        OhdaDate = ohadData.Data.OhdaDate,
                        EmpId=ohadData.Data.EmpId,
                        //EmpId = Convert.ToInt64(ohadData.Data.EmpCode),
                        EmpName = ohadData.Data.EmpName,
                        Note = ohadData.Data.Note,
                        EmpIdTo = ohadData.Data.EmpIdRecipient,
                        EmpNameTo = ohadData.Data.EmpNameRecipient,

                    };
                    return Ok(await Result<HrOhadDetailMV>.FailAsync("ufffalse"));
                }


                var getDetails = await hrServiceManager.HrOhadDetailService.GetAllVW(x => x.OhdaId == OhadId  && x.EmpId == ohadData.Data.EmpId);

                if (getDetails == null)
                {
                    return Ok(await Result<List<object>>.FailAsync(localization.GetResource1("   رقم الموظف غير متوفر")));

                }
                var LASTENTITY = getDetails.Data.GroupBy(x => x.ItemId).Select(g => new
                {
                    ItemId = g.Key,
                    ItemName = g.Select(x => x.ItemName).FirstOrDefault(),
                    RemainingQuantity = g.Sum(x => x.QtyOut) + g.Sum(x => x.QtyIn),
                    TotalQtyIn = g.Sum(x => x.QtyIn),
                    OhadDate = g.Select(x => x.OhdaDate).FirstOrDefault(),
                    OhadWantDroping = g.Select(x => x.QtyOut).FirstOrDefault(),
                    Note = ""


                });

                return Ok(await Result<object>.SuccessAsync(LASTENTITY));
                //var OhadDetails = await hrServiceManager.HrOhadDetailService.GetAllVW(x => x.OhdaId == ohadData.Data.OhdaId&&x.EmpId== ohadData.Data.EmpId&&x.IsDeleted==false);

                //foreach (var item in OhadDetails.Data)
                //{
                //    var totalQtyIn = item.QtyIn;
                //    var totalQtyOut = item.QtyOut;
                //    var newRecord = new HrOhadDetailMV
                //    {

                //        Code =item.Code,
                //        OhdaDate=item.OhdaDate,
                //        ItemId = item.ItemId,
                //        ItemName = item.ItemName,
                //        ActualQuantity= totalQtyIn,
                //        OtyDroping= totalQtyOut,
                //        OtyWantsDroping=item.QtyOut,
                //        Note = item.Note,

                //    };
                //    ohadDetailsList.Add(newRecord);
                //}
                //var returnItem = new HrOhadEditDto
                //{
                //    Code = ohadData.Data.Code,
                //    OhdaDate = ohadData.Data.OhdaDate,
                //    EmpId = ohadData.Data.EmpId,
                //    EmpName = ohadData.Data.EmpName,
                //    Note = ohadData.Data.Note,
                //    EmpIdTo = ohadData.Data.EmpIdRecipient,
                //    EmpNameTo = ohadData.Data.EmpNameRecipient,

                //    hrDetails = ohadDetailsList,
                //};
                //return Ok(await Result<HrOhadEditDto>.SuccessAsync(returnItem));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrOhadEditDto>.FailAsync($"====== Exp in HRDependentsController getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("removeHrDropingOhad")]
        public async Task<IActionResult> removeHrDropingOhad(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(1259, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id <= 0)
            {
                return Ok(await Result<object>.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
            }

            try
            {
                var del = await hrServiceManager.HrOhadService.removeHrDropingOhad(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result<object>.SuccessAsync("DropingOhad deleted successfully"));
                }
                return Ok(await Result<object>.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }
    }

}
