using System.Linq.Expressions;
using Castle.MicroKernel.Registration;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpDamageAssetAssessmentController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpDamageAssetAssessmentController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpDamageAssetAssessmentAddDto entity)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var result = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add DamageAssetAssessment, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("AddDamageAssessmen")]
        public async Task<ActionResult> AddDamageAssessmen(BcmCmpDamageAssetAssessmentAddDto entity)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var result = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.AddAddDamageAssetAssessmen(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add DamageAssetAssessment, MESSAGE: {ex.Message}"));
            }

        }



        [HttpPost("UpdateDamagAssessmen")]
        public async Task<ActionResult> UpdateDamagAssessmen(BcmCmpDamageAssetAssessmentEditDto entity)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var result = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.UpdateDamagAssessmen(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add DamageAssetAssessment, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpDamageAssetAssessmentFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().ToList();
                if (filter.CrisesEventId != null && filter.CrisesEventId != 0)
                {
                    result = result.Where(c => c.CrisesEventId == filter.CrisesEventId).ToList();
                }
                if (filter.ReportPreparedBy > 0)
                {
                    result = result.Where(c => c.ReportPreparedBy == filter.ReportPreparedBy).ToList();
                }
                if (!string.IsNullOrEmpty(filter.DisruptionDescription))
                {
                    result = result.Where(c => c.DisruptionDescription.ToLower().Contains(filter.DisruptionDescription.ToLower())).ToList();
                }
                if (!string.IsNullOrEmpty(filter.NatureofDamage))
                {
                    result = result.Where(c => c.NatureofDamage.ToLower().Contains(filter.NatureofDamage.ToLower())).ToList();
                }

                return Ok(Result<List<BcmCmpDamageAssetAssessmentVw>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search DamageAssetAssessment, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpDamageAssetAssessmentFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpDamageAssetAssessmentVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || u.CrisesEventId == request.Filter.CrisesEventId)
                      && (request.Filter.BcmLocation == 0 || u.BcmLocation == request.Filter.BcmLocation)
                      && (request.Filter.ReportPreparedBy == 0 || u.ReportPreparedBy == request.Filter.ReportPreparedBy)
                     && (string.IsNullOrEmpty(request.Filter.NatureofDamage) || u.NatureofDamage.Contains(request.Filter.NatureofDamage))
                      && (string.IsNullOrEmpty(request.Filter.DisruptionDescription) || u.DisruptionDescription.Contains(request.Filter.DisruptionDescription))
                       && (string.IsNullOrEmpty(request.Filter.NatureofDamage) || u.NatureofDamage.Contains(request.Filter.NatureofDamage))
                        && (string.IsNullOrEmpty(request.Filter.ExpectedTimeForRecovery) || u.ExpectedTimeForRecovery.Contains(request.Filter.ExpectedTimeForRecovery))

                     ;

                }

                var itemsAll = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpDamageAssetAssessmentVw>> items = new Result<IEnumerable<BcmCmpDamageAssetAssessmentVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Filter DamageAssetTypeCrises, MESSAGE: {ex.Message}"));
            }
        }


        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                var item = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete DamageAssetTypeCrises, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpDamageAssetAssessmentEditDto entity)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit DamageAssetAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var List = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetAllVW(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(resut);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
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


                var item = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
             
               
                var Type = await crisesServiceManager.BcmCmpAssetTypeService.GetAll(tep => tep.IsDeleted == false);
                if (item.Succeeded)
                {
                    var Types = Type.Data.ToList();
                    List<BcmCmpDamagedAssetsDetailDto> datails = new List<BcmCmpDamagedAssetsDetailDto>();
                    foreach (var initem in Types)
                    {
                        var Damagedetail = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetOne(m => m.DisruptionAffectedTypeId == initem.Id && m.DamageAssetId == id && m.IsDeleted == false);

                        if (Damagedetail.Succeeded)
                        {
                            var detail = new BcmCmpDamagedAssetsDetailDto()
                            {
                                Id = Damagedetail.Data.Id,
                                DisruptionAffectedTypeId = initem.Id,
                                DamageAssetId = id,
                                Name = initem.Name,
                                DisruptionNatureDescription = Damagedetail.Data.DisruptionNatureDescription,

                            };
                            datails.Add(detail);

                        }
                        else
                        {
                            var detail = new BcmCmpDamagedAssetsDetailDto()
                            {
                                Id = 0,
                                DisruptionAffectedTypeId = initem.Id,
                                DamageAssetId = id,
                                DisruptionNatureDescription = " ",
                                Name = initem.Name,
                            };
                            datails.Add(detail);

                        }


                    }


                    DamageAssetAssessmentVw master = new DamageAssetAssessmentVw
                    {
                        Id=item.Data.Id,
                        NatureofDamage=item.Data.NatureofDamage,
                        DisruptionDescription = item.Data.DisruptionDescription,
                        IsDeleted = item.Data.IsDeleted,
                        SiteSafeForContinuing =item.Data.SiteSafeForContinuing,
                        BcmLocation = item.Data.BcmLocation,
                        ExpectedTimeForRecovery = item.Data.ExpectedTimeForRecovery,
                        CrisesEventId = item.Data.CrisesEventId,
                        YesNoDescription = item.Data.YesNoDescription,
                        ReportDate = item.Data.ReportDate,
                        TypeDisruptionId = item.Data.TypeDisruptionId,
                        TypeDisruption = item.Data.TypeDisruption,
                         ReportEmployee =   item.Data.ReportEmployee,
                         ReportPreparedBy  = item.Data.ReportPreparedBy,
                         Location = item.Data.Location,
                         Details=datails,

                    };

                    return Ok(await Result<DamageAssetAssessmentVw>.SuccessAsync(master));


                }


 
               return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById DamagAssetCrises, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetForUpdate<BcmCmpDamageAssetAssessmentEditDto>(id);

               
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit DamagAssetCrises, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetByIdUpadte")]
        public async Task<IActionResult> GetByIdUpadte(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }
                BcmCmpDamageAssetAssessmentEditDto master = new BcmCmpDamageAssetAssessmentEditDto();
                var item = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetForUpdate<BcmCmpDamageAssetAssessmentEditDto>(Id);
                var Type=await crisesServiceManager.BcmCmpAssetTypeService.GetAll(tep=>tep.IsDeleted==false);
                if (item.Succeeded)
                {
                   var Types = Type.Data.ToList();
                    List<BcmCmpDamagedAssetsDetailDto> datails = new List<BcmCmpDamagedAssetsDetailDto>();
                    foreach (var initem in Types)
                    {
                        var Damagedetail= await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetOne(m=>m.DisruptionAffectedTypeId== initem.Id && m.DamageAssetId==Id && m.IsDeleted==false);
                        
                        if (Damagedetail.Succeeded)
                        {
                            var detail = new BcmCmpDamagedAssetsDetailDto()
                            {
                                Id = Damagedetail.Data.Id,
                                DisruptionAffectedTypeId = initem.Id,
                                DamageAssetId = Id,
                                Name= initem.Name,
                                DisruptionNatureDescription = Damagedetail.Data.DisruptionNatureDescription,
                               
                            };
                            datails.Add(detail);

                        }
                        else
                        {
                            var detail = new BcmCmpDamagedAssetsDetailDto()
                            {
                                Id =0,
                                DisruptionAffectedTypeId = initem.Id,
                                DamageAssetId = Id,
                                DisruptionNatureDescription = " ",
                                Name = initem.Name,
                            };
                            datails.Add(detail);

                        }


                    }


                    item.Data.Details= datails;
                    return Ok(item);


                }



                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdUpadte Damage AssetCrises, MESSAGE: {ex.Message}"));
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


    }
}
