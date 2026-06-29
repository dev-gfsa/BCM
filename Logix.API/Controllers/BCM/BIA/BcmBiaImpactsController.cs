using System.Collections.Generic;
using System.Linq.Expressions;
using Logix.API.Controllers.BCMReports.BIAReport.ViewModel;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BIA
{
    public class BcmBiaImpactsController : BaseBCMBIAApiController //BiaImpact 
    {
        private readonly IBCMBIAServiceManager BIAServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string[] _includes = { nameof(BcmBiaImpactDto.BcmBiaImpactCriteria), nameof(BcmBiaImpactDto.BcmBiaImpactPeriod), nameof(BcmBiaImpactDto.BcmBiaPeriodImpact), nameof(BcmBiaImpactDto.BcmBiaAssessment) };
        private readonly int _permissionId = 12;

        public BcmBiaImpactsController(IBCMBIAServiceManager BIAServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.BIAServiceManager = BIAServiceManager;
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

                var items = await BIAServiceManager.BcmBiaImpactService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBiaImpactFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmBiaImpactDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (request.Filter.BcmBiaImpactCriteriaId == null || u.BcmBiaImpactCriteriaId == request.Filter.BcmBiaImpactCriteriaId)
                           && (request.Filter.BcmBiaPeriodImpactId == null || u.BcmBiaPeriodImpactId == request.Filter.BcmBiaPeriodImpactId)
                           && (request.Filter.BcmBiaImpactPeriodId == null || u.BcmBiaImpactPeriodId == request.Filter.BcmBiaImpactPeriodId)
                           && (request.Filter.BcmBiaAssessmentId == null || u.BcmBiaAssessmentId == request.Filter.BcmBiaAssessmentId);
                }
                var itemsAll = await BIAServiceManager.BcmBiaImpactService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmBiaImpactDto>> items = new Result<IEnumerable<BcmBiaImpactDto>>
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
        public async Task<ActionResult> Search(BcmBiaImpactFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await BIAServiceManager.BcmBiaImpactService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmBiaImpactDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }




        [HttpGet("DisruptionImpact")]
        public async Task<ActionResult> DisruptionImpact(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                 List<DisruptionImpact> list=new List<DisruptionImpact>();
                var BcmBiaAssessmentId = Id;
                var ImpactCriteria = await BIAServiceManager.BcmBiaImpactCriteriaService.GetAll(m => m.IsDeleted == false);
                var ImpactCriterias= ImpactCriteria.Data.ToList();
                var Impactperiod= await BIAServiceManager.BcmBiaImpactPeriodService.GetAll(m => m.IsDeleted == false);
                var Impactperiods= Impactperiod.Data.ToList();

                foreach (var item in ImpactCriterias)
                {
                    List<BcmBiaImpactDto> BiaImpacts = new List<BcmBiaImpactDto>();
                    DisruptionImpact Criteria = new DisruptionImpact();

                    Criteria.Id = Id;
                    Criteria.Name = item.Name;
                    foreach (var period in Impactperiods)
                    {
                        var impact = await BIAServiceManager.BcmBiaImpactService.GetOne(c => c.IsDeleted == false && c.BcmBiaAssessmentId == Id && c.BcmBiaImpactCriteriaId == item.Id && c.BcmBiaImpactPeriodId == period.Id, _includes);
                        if (impact.Succeeded) {

                            BiaImpacts.Add(impact.Data);
                        }
                        else
                        {
                            var BiaImpact = new BcmBiaImpactDto()
                            {
                              
                                BcmBiaAssessmentId = Id,
                                BcmBiaImpactPeriodId = period.Id,
                                BcmBiaImpactCriteriaId= item.Id

                            };
                            BiaImpacts.Add(BiaImpact);

                        }
                    }
                    Criteria.BcmBiaImpact = BiaImpacts;
                    list.Add(Criteria);
                }

                IResult<List<DisruptionImpact>> items = new Result<List<DisruptionImpact>>
                {
                    Data = list,
                    RowCount = ImpactCriteria.Data.Count(),
                    Status = ImpactCriteria.Status,
                    Succeeded = ImpactCriteria.Succeeded,
                };

                return Ok(items);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }

        [HttpPost("UpdateDisruptionImpact")]
        public async Task<ActionResult> UpdateDisruptionImpact(List<DisruptionImpact> list)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (list.Count()<0)
                    return Ok(await Result.FailAsync("BcmBiaImpactCriteriaId is Required", 422));

               

                #endregion

                var add = await BIAServiceManager.BcmBiaImpactService.UpdateDisruptionImpact(list);
                return Ok(add);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmBiaImpactAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (!obj.BcmBiaImpactCriteriaId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaImpactCriteriaId is Required", 422));

                if (!obj.BcmBiaImpactPeriodId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaImpactPeriodId is Required", 422));

                if (!obj.BcmBiaPeriodImpactId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaPeriodImpactId is Required", 422));

                if (!obj.BcmBiaAssessmentId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaAssessmentId is Required", 422));

                #endregion

                var add = await BIAServiceManager.BcmBiaImpactService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmBiaImpactEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (!obj.BcmBiaImpactCriteriaId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaImpactCriteriaId is Required", 422));

                if (!obj.BcmBiaImpactPeriodId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaImpactPeriodId is Required", 422));

                if (!obj.BcmBiaPeriodImpactId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaPeriodImpactId is Required", 422));

                if (!obj.BcmBiaAssessmentId.HasValue)
                    return Ok(await Result.FailAsync("BcmBiaAssessmentId is Required", 422));

                #endregion

                var update = await BIAServiceManager.BcmBiaImpactService.Update(obj);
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BIAServiceManager.BcmBiaImpactService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BIAServiceManager.BcmBiaImpactService.GetForUpdate<BcmBiaImpactEditDto>(id);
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

                var delete = await BIAServiceManager.BcmBiaImpactService.Remove(id);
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
