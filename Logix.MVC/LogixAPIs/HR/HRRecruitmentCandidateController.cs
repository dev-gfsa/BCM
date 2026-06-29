using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.HR
{

    // المرشحين
    public class HRRecruitmentCandidateController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRRecruitmentCandidateController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrRecruitmentCandidateFilterDto filter)
        {
            var chk = await permission.HasPermission(573, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrRecruitmentCandidateFilterDto> resultList = new List<HrRecruitmentCandidateFilterDto>();
                var items = await hrServiceManager.HrRecruitmentCandidateService.GetAllVW(e => e.IsDeleted == false&&e.FacilityId==session.FacilityId);
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.Name))
                        {
                            res = res.Where(r => r.Name != null && r.Name.Contains(filter.Name));
                        }

                        if (filter.VacancyId>0&& filter.VacancyId!=null)
                        {
                            res = res.Where(r => r.VacancyId != null && r.VacancyId==filter.VacancyId);
                        }
                        if (filter.NationalityId>0 &&filter.NationalityId!=null)
                        {
                            res = res.Where(r => r.NationalityId != null && r.NationalityId == filter.NationalityId);
                        }
                        if (filter.Gender>0 && filter.Gender!=null)
                        {
                            res = res.Where(r => r.Gender != null && r.Gender == filter.Gender);
                        }
                        if (filter.QualificationId>0)
                        {
                            res = res.Where(r => r.QualificationId != null && r.QualificationId == filter.QualificationId);
                        }
                        if (filter.SpecializationId>0 && filter.SpecializationId !=null)
                        {
                            res = res.Where(r => r.SpecializationId != null && r.SpecializationId == filter.SpecializationId);
                        }
                        if (filter.MaritalStatus>0)
                        {
                            res = res.Where(r => r.MaritalStatus != null && r.MaritalStatus == filter.MaritalStatus);
                        }

                        if (filter.YearOfExp>0 && filter.YearOfExp !=null)
                        {
                            res = res.Where(r => r.YearOfExp != null && r.YearOfExp == filter.YearOfExp);
                        }
                        if (!string.IsNullOrEmpty(filter.RangeExperience))
                        {
                            res = res.Where(r => r.RangeExperience != null && r.RangeExperience.Contains(filter.RangeExperience) );
                        }
                        if (!string.IsNullOrEmpty(filter.YearGraduation))
                        {
                            res = res.Where(r => r.YearGraduation != null && r.YearGraduation.Contains(filter.YearGraduation ));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrRecruitmentCandidateFilterDto
                            {
                                Id = item.Id,
                                Name = item.Name,
                                VacancyName=item.VacancyName,   
                                QualificationName=item.QualificationName,
                                SpecializationName=item.SpecializationName, 
                                University=item.University,
                                YearGraduation=item.YearGraduation, 
                                YearOfExp=item.YearOfExp,
                                RangeExperience=item.RangeExperience,
                                BirthDate=item.BirthDate,   
                                Mobile=item.Mobile,
                                Email=item.Email,
                                NationalityName=item.NationalityName,
                                CreatedOn = item.CreatedOn.ToString(),

                        };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrRecruitmentCandidateFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrRecruitmentCandidateFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrRecruitmentCandidateFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrRecruitmentCandidateFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrJobLevelFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrRecruitmentCandidateDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(573, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrRecruitmentCandidateService.RecruitmentCandidateAdd(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Hr Recruitment Candidate Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrRecruitmentCandidateEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(573, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrRecruitmentCandidateEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrRecruitmentCandidateService.RecruitmentCandidateEdit(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrRecruitmentCandidateEditDto>.FailAsync($"====== Exp in Edit Hr Recruitment Candidate Controller, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(573, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrRecruitmentCandidateService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete Hr Recruitment Candidate Controller, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            HrRecruitmentCandidateGetByIdDto result = new HrRecruitmentCandidateGetByIdDto();
            List <HrRecruitmentCandidateKpiDVw> listOfItems = new List<HrRecruitmentCandidateKpiDVw>();
            try
            {
                var chk = await permission.HasPermission(573, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }
                var item = await hrServiceManager.HrRecruitmentCandidateService.GetOneVW(x => x.Id == Id);
                if (!item.Succeeded) return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                result.candidateData = item.Data;
                var GetAppIDKPIByCandidateID = await hrServiceManager.HrRecruitmentCandidateKpiService.GetAllVW(x => x.CandidateId == Id);
               if(GetAppIDKPIByCandidateID.Data.Any())
                {
                    var AppId = GetAppIDKPIByCandidateID.Data?.Any() == true ? GetAppIDKPIByCandidateID.Data.Max(x => x.AppId) : 0;
                    if (AppId != 0)
                    {
                        var GetHRRecruitmentCandidateKPIByAppID = await hrServiceManager.HrRecruitmentCandidateKpiService.GetOneVW(X=>X.AppId== AppId);
                        result.EvaDate = GetHRRecruitmentCandidateKPIByAppID.Data.EvaDate;
                        result.TemName = GetHRRecruitmentCandidateKPIByAppID.Data.TemName;
                        result.CandidateName = GetHRRecruitmentCandidateKPIByAppID.Data.CandidateName;
                        result.VacancyName= GetHRRecruitmentCandidateKPIByAppID.Data.VacancyName;   
                            var GetHRRecruitmentCandidateKPID = await hrServiceManager.HrRecruitmentCandidateKpiDService.GetAllVW(x => x.KpiId == GetHRRecruitmentCandidateKPIByAppID.Data.Id);
                            foreach (var newCandidateKPID in GetHRRecruitmentCandidateKPID.Data)
                            {

                            listOfItems.Add(newCandidateKPID);
                            }
                        result.allDetails= listOfItems.ToList(); 
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrRecruitmentCandidateDto>.FailAsync($"====== Exp in Hr Recruitment Candidate Controller getById, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetHRRecruitmentCandidateForAcceptance")]
        public async Task<IActionResult> GetHRRecruitmentCandidateForAcceptance(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(573, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrRecruitmentCandidateService.GetOneVW(x => x.Id == Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in Hr Job Grade Controller getById, MESSAGE: {ex.Message}"));
            }
        }
    }
}