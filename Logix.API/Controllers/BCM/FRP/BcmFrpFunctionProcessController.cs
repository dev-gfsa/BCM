using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.FRP;

using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.FRP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.FRP
{
    public class BcmFrpFunctionProcessController : BaseFrpApiController
    {

        private readonly IBCMFRPServiceManager frpFunProcessServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 22;

        public BcmFrpFunctionProcessController(
            IBCMFRPServiceManager frpFunProcessServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization
            )
        {
            this.frpFunProcessServiceManager = frpFunProcessServiceManager;
            this.permission = permission;
            this.localization = localization;

        }


        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {

                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmFrpFunctionProcessAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(BcmFrpFunctionProcessFilterDto request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                // ...  this function check in Data Notation in DTOS  IsRequier Or Not....!

                //if (!ModelState.IsValid)
                //    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));




                var itemsAll = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.GetAllVW(n => n.IsDeleted == false
                && (string.IsNullOrEmpty(request.Name) || n.Name.Contains(request.Name))
                || (string.IsNullOrEmpty(request.Details) || n.Details.Contains(request.Details))
                || (string.IsNullOrEmpty(request.Frequency) || n.Frequency.Contains(request.Frequency))
                || (request.PrimaryPerson == null || n.PrimaryPerson == 0 || n.PrimaryPerson == request.PrimaryPerson)
                || (request.AlternativePersom == null || n.AlternativePersom == 0 || n.AlternativePersom == request.AlternativePersom)

                );




                if (itemsAll.Succeeded)
                {

                    var res = itemsAll.Data.AsQueryable();

                    // your Conditions ....

                    if (res.Count() > 0)
                    {

                        return Ok(await Result<List<BcmFrpFunctionProcessVw>>.SuccessAsync(res.ToList(), ""));

                    }
                    return Ok(await Result<List<BcmFrpFunctionProcessVw>>.SuccessAsync(res.ToList(), localization.GetResource1("NosearchResult")));
                }
                else
                {

                    return Ok(await Result.FailAsync(itemsAll.Status.message));
                }
                return Ok(itemsAll);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmFrpFunctionProcessFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                //if (!ModelState.IsValid)
                //    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var itemsAll = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.GetAllVW(n => n.IsDeleted == false
               && (string.IsNullOrEmpty(filter.Name) || n.Name.Contains(filter.Name))
               && (string.IsNullOrEmpty(filter.Details) || n.Details.Contains(filter.Details))
               && (string.IsNullOrEmpty(filter.Frequency) || n.Frequency.Contains(filter.Frequency))
               && (filter.PrimaryPerson == null || n.PrimaryPerson == 0 || n.PrimaryPerson == filter.PrimaryPerson)
               );

                if (itemsAll.Succeeded)
                {

                    var res = itemsAll.Data.AsQueryable();

                    // your Conditions ....

                    if (res.Count() > 0)
                    {

                        return Ok(await Result<List<BcmFrpFunctionProcessVw>>.SuccessAsync(res.ToList(), ""));

                    }
                    return Ok(await Result<List<BcmFrpFunctionProcessVw>>.SuccessAsync(res.ToList(), localization.GetResource1("NosearchResult")));
                }
                else
                {

                    return Ok(await Result.FailAsync(itemsAll.Status.message));
                }
                return Ok(itemsAll);


            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmFrpFunctionProcessEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.GetForUpdate<BcmFrpFunctionProcessEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await frpFunProcessServiceManager.BcmFrpFunctionProcessService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                return Ok(await Result<int>.SuccessAsync(_permissionId));
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

    }

}
