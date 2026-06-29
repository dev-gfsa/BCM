using System.Linq.Expressions;
using System.Net.Http;
using Logix.API.Controllers.BCM.ViewModels;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BCA
{
    public class BcmBcaCorrectiveActionFormController : BaseBCAApiController
    {
        private readonly IBcaServiceManager bcaServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 24;
		private readonly HttpClient _httpClient;


		public BcmBcaCorrectiveActionFormController(
           IBcaServiceManager bcaServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization,
		   HttpClient httpClient)
        {
            this.bcaServiceManager = bcaServiceManager;
            this.permission = permission;
            this.localization = localization;
			this._httpClient = httpClient;
		}

		[HttpGet("GetAll")]
		public async Task<ActionResult> GetAll()
		{
			try
			{
				var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
				if (!chk)
					return Ok(await Result.AccessDenied("AccessDenied"));

				var items = await bcaServiceManager.BcmBcaCorrectiveActionFormService.GetAllVW(x => x.IsDeleted == false);
				return Ok(items);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				// return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
			}
		}

		[HttpPost("GetAllPaginationFilter")]
		public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBcaCorrectiveActionFormFilterDto> request)
		{
			try
			{
				var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
				if (!chk)
					return Ok(await Result.AccessDenied("AccessDenied"));

				if (!ModelState.IsValid)
					return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
				Expression<Func<BcmBcaCorrectiveActionFormVw, bool>> filterExpression;
				if (request.Filter == null)
				{
					filterExpression = u => u.IsDeleted == false;
				}
				else
				{
					filterExpression = u => u.IsDeleted == false
						   && (u.FormSubject.Contains(request.Filter.FormSubject) || string.IsNullOrEmpty(request.Filter.FormSubject))
						   && (u.AgendaTopic.Contains(request.Filter.AgendaTopic) || string.IsNullOrEmpty(request.Filter.AgendaTopic))
						   && (u.MinutesofMeeting.Contains(request.Filter.MinutesofMeeting) || string.IsNullOrEmpty(request.Filter.MinutesofMeeting))
						   && (u.MeetingConclusion.Contains(request.Filter.MeetingConclusion) || string.IsNullOrEmpty(request.Filter.MeetingConclusion))
						   && (u.ResourcesRequired.Contains(request.Filter.ResourcesRequired) || string.IsNullOrEmpty(request.Filter.ResourcesRequired))
						   && (request.Filter.ImprovementActionPlanId == null || u.ImprovementActionPlanId == request.Filter.ImprovementActionPlanId)
						   && (request.Filter.FormLocation == null || u.FormLocation == request.Filter.FormLocation)
						   && (request.Filter.MeetingCalledBy == null || u.MeetingCalledBy == request.Filter.MeetingCalledBy);
				}
				var itemsAll = await bcaServiceManager.BcmBcaCorrectiveActionFormService.GetAllVW(filterExpression);
				IResult<IEnumerable<BcmBcaCorrectiveActionFormVw>> items = new Result<IEnumerable<BcmBcaCorrectiveActionFormVw>>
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
				// return Ok(await Result.FailAsync($"====== Exp in Search BcmBcaCorrectiveActionForm, MESSAGE: {ex.Message}"));
			}
		}

		[HttpPost("Search")]
		public async Task<ActionResult> Search(BcmBcaCorrectiveActionFormFilterDto filter)
		{
			try
			{
				var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
				if (!chk)
					return Ok(await Result.AccessDenied("AccessDenied"));

				var items = await bcaServiceManager.BcmBcaCorrectiveActionFormService.GetAll(x =>
					x.IsDeleted == false
					&& (filter.ImprovementActionPlanId == 0 || filter.ImprovementActionPlanId == x.ImprovementActionPlanId)
					&& (filter.FormLocation == 0 || filter.FormLocation == x.FormLocation)
					&& (filter.MeetingCalledBy == 0 || filter.MeetingCalledBy == x.MeetingCalledBy)
					&& (string.IsNullOrEmpty(filter.FormSubject) || filter.FormSubject == x.FormSubject)
					&& (string.IsNullOrEmpty(filter.AgendaTopic) || filter.AgendaTopic == x.AgendaTopic)
					&& (string.IsNullOrEmpty(filter.MinutesofMeeting) || filter.MinutesofMeeting == x.MinutesofMeeting)
					&& (string.IsNullOrEmpty(filter.MeetingConclusion) || filter.MeetingConclusion == x.MeetingConclusion)
					&& (string.IsNullOrEmpty(filter.ResourcesRequired) || filter.ResourcesRequired == x.ResourcesRequired)
					   );
				if (items.Succeeded)
				{

					var res = items.Data;


					return Ok(await Result<List<BcmBcaCorrectiveActionFormDto>>.SuccessAsync(res.ToList()));
				}
				return Ok(items);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				//return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
			}
		}


		[HttpPost("Add")]
		public async Task<ActionResult> Add(BcmBcaCorrectiveActionFormDto obj)
		{
			try
			{
				var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
				if (!chk)
					return Ok(await Result.AccessDenied("AccessDenied"));

				if (!ModelState.IsValid)
					return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

				var add = await bcaServiceManager.BcmBcaCorrectiveActionFormService.Add(obj);
				return Ok(add);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				//return Ok(await Result.FailAsync($"====== Exp in Add BcmBcaCorrectiveActionForm, MESSAGE: {ex.Message}"));
			}
		}

		[HttpPost("Edit")]
		public async Task<ActionResult> Edit(BcmBcaCorrectiveActionFormEditDto obj)
		{
			try
			{
				var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
				if (!chk)
					return Ok(await Result.AccessDenied("AccessDenied"));

				if (!ModelState.IsValid)
					return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

				var update = await bcaServiceManager.BcmBcaCorrectiveActionFormService.Update(obj);
				return Ok(update);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				//return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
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

				var item = await bcaServiceManager.BcmBcaCorrectiveActionFormService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
				return Ok(item);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				//return Ok(await Result.FailAsync($"====== Exp in GetById BcmBiaAssessment, MESSAGE: {ex.Message}"));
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

				var item = await bcaServiceManager.BcmBcaCorrectiveActionFormService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
				return Ok(item);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				//return Ok(await Result.FailAsync($"====== Exp in GetById SysLookupDataController, MESSAGE: {ex.Message}"));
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

				var delete = await bcaServiceManager.BcmBcaCorrectiveActionFormService.Remove(id);
				return Ok(delete);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
				// return Ok(await Result.FailAsync($"====== Exp in Delete SysLookupDataController, MESSAGE: {ex.Message}"));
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
				//return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
			}
		}


		//[HttpGet("GetReport/{id}")]
		//public async Task<IActionResult> GetReport(long id)
		//{
		//	try
		//	{
		//		var response = await _httpClient.GetAsync($"http://localhost:5001/BCA/Index/{id}");
		//		if (response.IsSuccessStatusCode)
		//		{
		//			var content = await response.Content.ReadAsStringAsync();
		//			return Content(content, "text/html");
		//		}
		//		else
		//		{
		//			return StatusCode((int)response.StatusCode, "Error retrieving report");
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		Log.Error(ex, "{Message}", ex.Message);
		//		return StatusCode(500, "Internal server error");
		//	}
		//}
	}
}
