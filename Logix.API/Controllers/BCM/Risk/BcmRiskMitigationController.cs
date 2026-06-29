using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Risk
{
    public class BcmRiskMitigationController : BaseRiskApiController
    {
        private readonly IBcmRiskServiceManager bcmRiskServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 13;


        public BcmRiskMitigationController(
           IBcmRiskServiceManager bcmRiskServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.bcmRiskServiceManager = bcmRiskServiceManager;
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

                var items = await bcmRiskServiceManager.BcmRiskMitigationService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmRiskMitigationFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var itemsAll = await bcmRiskServiceManager.BcmRiskMitigationService.GetAllVW(X => X.Risksid == request.Filter.Risksid);

                IResult<IEnumerable<BcmRiskMitigationVw>> items = new Result<IEnumerable<BcmRiskMitigationVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRiskMitigation, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmRiskMitigationFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmRiskServiceManager.BcmRiskMitigationService.GetAll(x =>
                    x.IsDeleted == false
                   && (filter.Id == 0 || filter.Id == x.Id)
                   && (filter.Risksid == 0 || filter.Risksid == x.Risksid)
                   && (filter.RiskRevisedScore == 0 || filter.RiskRevisedScore == x.RiskRevisedScore)
                   && (filter.RiskAcceptanceAction == 0 || filter.RiskAcceptanceAction == x.RiskAcceptanceAction)
                   && (filter.RivisedRisdualRiskimpact == 0 || filter.RivisedRisdualRiskimpact == x.RivisedRisdualRiskimpact)
                   && (filter.RivisedLikelihood == 0 || filter.RivisedLikelihood == x.RivisedLikelihood)
                   && (filter.RisdualRisk == 0 || filter.RisdualRisk == x.RisdualRisk)
                   && (filter.ControlRating == 0 || filter.ControlRating == x.ControlRating)
                   && (filter.ControlId == 0 || filter.ControlId == x.ControlId)
                   && (string.IsNullOrEmpty(filter.RiskAcceptanceJustification) || filter.RiskAcceptanceJustification == x.RiskAcceptanceJustification)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmRiskMitigationDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRiskMitigation, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmRiskMitigationDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmRiskServiceManager.BcmRiskMitigationService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmRiskMitigationEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmRiskServiceManager.BcmRiskMitigationService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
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
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmRiskServiceManager.BcmRiskMitigationService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmBiaAssessment, MESSAGE: {ex.Message}"));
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

                var item = await bcmRiskServiceManager.BcmRiskMitigationService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById SysLookupDataController, MESSAGE: {ex.Message}"));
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

                var delete = await bcmRiskServiceManager.BcmRiskMitigationService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysLookupDataController, MESSAGE: {ex.Message}"));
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
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(long id, string status, CancellationToken cancellationToken)
        {
            if (id == 0 || string.IsNullOrEmpty(status))
            {
                return BadRequest("Invalid data");
            }

            var result = await bcmRiskServiceManager.BcmRiskMitigationService.UpdateStatus(id, status, cancellationToken);

            if (result.Succeeded)
            {
                return Ok(result);
            }

            return BadRequest("Invalid data${{result}}");
        }

		[HttpPost("CalculateMitigScore")]
		public async Task<ActionResult> CalculateMitigScore(long riskId,long controlId)
        {
            try
			{
				double rivisedImpact = 0;
				double rivisedLikelihood =0;
				double risdualRisk = 0;

				double totalImpact = 0;
				double riskLikelyhood = 0;
				double effectivnessRate = 0;
                var getAssesment = await bcmRiskServiceManager.BcmRiskAssessmentService.GetOne(x => x.Risksid == riskId && x.IsDeleted == false);
                if (getAssesment.Succeeded)
                {
					totalImpact = getAssesment.Data.TotalImpact ?? 0;
					riskLikelyhood = getAssesment.Data.RiskLikelyhood ?? 0;
				}

                var getControl = await bcmRiskServiceManager.BcmRiskControlService.GetOneVW(x => x.Id == controlId && x.IsDeleted == false);
                if (getControl.Succeeded)
                    effectivnessRate = getControl.Data.EffectivnessRate ?? 0;

                // calculate

				rivisedImpact = totalImpact - (totalImpact * (effectivnessRate / 100));
                rivisedImpact = Math.Ceiling(rivisedImpact);

				rivisedLikelihood = riskLikelyhood * (effectivnessRate / 100);
                rivisedLikelihood = Math.Ceiling(rivisedLikelihood);

				risdualRisk = rivisedImpact * rivisedLikelihood;
                risdualRisk = Math.Ceiling(risdualRisk);


				return Ok(await Result<object>.SuccessAsync(new { rivisedLikelihood, rivisedImpact, risdualRisk }));
                //return Ok(await Result<object>.SuccessAsync(new
                //{
                //    rivisedLikelihood = Math.Round(rivisedLikelihood),
                //    rivisedImpact = Math.Round(rivisedImpact),
                //    risdualRisk = Math.Round(risdualRisk)
                //}));
            }
            catch
            {
                return BadRequest();
			}
        }

	}
}
