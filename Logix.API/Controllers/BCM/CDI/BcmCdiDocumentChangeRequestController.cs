using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CDI;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.CDI


{

    public class BcmCdiDocumentChangeRequestController : BaseBCMCDIApiController //BcmCdiDocumentChangeRequest 
    {
        private readonly IBCMCDIServiceManager bcmCdiServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 56;

        public BcmCdiDocumentChangeRequestController(
            IBCMCDIServiceManager bcmCdiServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.bcmCdiServiceManager = bcmCdiServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCdiDocumentChangeRequestAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                //if (obj.Name.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("Name is Required", 422));
                #endregion


                var add = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCdiDocumentChangeRequestFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                Expression<Func<BcmCdiDocumentChangeRequestVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.ChangeJustification.Contains(request.Filter.ChangeJustification) || string.IsNullOrEmpty(request.Filter.ChangeJustification))
                           && (u.ChangeSuggested.Contains(request.Filter.ChangeSuggested) || string.IsNullOrEmpty(request.Filter.ChangeSuggested))
                           && (request.Filter.DocId == null || u.DocId == request.Filter.DocId)
                           && (request.Filter.ProposerId == null || u.ProposerId == request.Filter.ProposerId)
                           && (request.Filter.DesignationId == null || u.DesignationId == request.Filter.DesignationId)
                           && (request.Filter.DepartmentId == null || u.DepartmentId == request.Filter.DepartmentId)
                           && (request.Filter.VerifiedById == null || u.VerifiedById == request.Filter.VerifiedById)
                           && (request.Filter.ApprovedById == null || u.ApprovedById == request.Filter.ApprovedById);
                }

                var itemsAll = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCdiDocumentChangeRequestVw>> items = new Result<IEnumerable<BcmCdiDocumentChangeRequestVw>>
                {
                    Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }





        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCdiDocumentChangeRequestFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.GetAll(x =>
                    x.IsDeleted == false);
                //&& (string.IsNullOrEmpty(filter.Name) || filter.Name == x.Name)
                //&& (string.IsNullOrEmpty(filter.Description) || filter.Description == x.Description)
                //   );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmCdiDocumentChangeRequestDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }







        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCdiDocumentChangeRequestEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.Update(obj);
                return Ok(update);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("No Id Updated")}"));
                }

                var item = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await bcmCdiServiceManager.BcmCdiDocumentChangeRequestService.Remove(id);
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
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }
    }


}
