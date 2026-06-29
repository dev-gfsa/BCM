using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Excersise
{

    public class BcmEtExercisesTestCalenderController : BaseBCMExercisesApiController
    {
        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;


        public BcmEtExercisesTestCalenderController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(CalenderAdd obj)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (obj.TemsList.Count <= 0) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoInPutData")}")); }

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                //if (obj.Name == "null") { Ok(await Result.FailAsync("this is Name required")); }
                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.CalenderAdd(obj);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtCalendarFilter {ex.Message}"));
            }

        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(CalenderEdit obj)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (obj.TemsList.Count <= 0) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoInPutData")}")); }
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.CalendarEdit(obj);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Edit BcmEtCalendarFilter {ex.Message}"));
            }

        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.GetAllCalender();
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtCalendarFilter {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(BcmEtCalenderFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.SearchCalender(filter);



                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp Search BcmEtCalendar {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<IActionResult> GetAllPaginationFilter(Request<BcmEtCalenderFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.SearchCalender(request.Filter);

                IResult<List<CalenderList>> result = new Result<List<CalenderList>>
                {
                    Data = item.Data.Skip(request.Skip).Take(request.Take).ToList(),
                    RowCount = item.Data.Count(),
                    Status = item.Status,
                    Succeeded = item.Succeeded,


                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAllPaginationFilter BcmEtCalendar {ex.Message}"));
            }
        }

        [HttpGet("Getplantest")]
        public async Task<ActionResult> Getplantest()
        {
            try
            {
                var list = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.GetPlanTestVw();
                return Ok(list);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAllPaginationFilter Getplantest {ex.Message}"));
            }
        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (Id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var item = await _excersiseServiceManager.BcmEtExercisesTestCalenderService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Deleted BcmEtCallTreeExerciseListum ,Massge{ex.Message}"));
            }
        }


    }
}
