using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfAppTypeService : GenericQueryService<WfAppType, WfAppTypeDto, WfAppTypeVw>, IWfAppTypeService
    {
        private readonly IWFRepositoryManager _wfRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public WfAppTypeService(IQueryRepository<WfAppType> queryRepository,
            IMapper mapper,
            IWFRepositoryManager wfRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper)
        {
            this._mapper = mapper;
            this._wfRepositoryManager = wfRepositoryManager;
            this.session = session;
            this.localization = localization;
        }

        public Task<IResult<WfAppTypeDto>> Add(WfAppTypeDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfAppTypeEditDto>> Update(WfAppTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<FormsPermissionDtoVM>>> Update(IEnumerable<FormsPermissionDtoVM> entities, CancellationToken cancellationToken = default)
        {
            //تعديل الصلاحيات على نماذج الأتمته (المجموعات والصلاحيات-الرئيسي

            if (entities == null) return await Result<IEnumerable<FormsPermissionDtoVM>>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                foreach (var item in entities)
                {
                    //get form data
                    var formData = await _wfRepositoryManager.WfAppTypeRepository.GetById(item.FormId);

                    if (formData != null)
                    {
                        if (item.FormSend)
                        {
                            if (!string.IsNullOrEmpty(formData.SysGroupId))
                            {
                                formData.SysGroupId = formData.SysGroupId.Replace(" ", "");
                                var sysGrpIdArray = formData.SysGroupId.Split(',');
                                if (!(sysGrpIdArray.Contains(item.GroupId.ToString())))
                                    formData.SysGroupId += "," + item.GroupId.ToString();
                            }
                            else
                                formData.SysGroupId += item.GroupId.ToString();
                        }
                        else
                        {
                            //form send is false
                            if (!string.IsNullOrEmpty(formData.SysGroupId))
                            {
                                formData.SysGroupId = formData.SysGroupId.Replace(" ", "");
                                var sysGrpIdArray = formData.SysGroupId.Split(',');
                                if (sysGrpIdArray.Contains(item.GroupId.ToString()))
                                {
                                    sysGrpIdArray = Array.FindAll(sysGrpIdArray, x => x != item.GroupId.ToString());

                                    // Join the remaining numbers back into a string
                                    string newSysGrpId = string.Join(",", sysGrpIdArray);
                                    formData.SysGroupId = newSysGrpId;
                                }
                            }
                        }

                        if (item.FormQery)
                        {
                            if (!(string.IsNullOrEmpty(formData.SysGroupQuery)))
                            {
                                formData.SysGroupQuery = formData.SysGroupQuery.Replace(" ", "");
                                var sysGrpQueryArray = formData.SysGroupQuery.Split(',');
                                if (!(sysGrpQueryArray.Contains(item.GroupId.ToString())))
                                    formData.SysGroupQuery += "," + item.GroupId.ToString();
                            }
                            else
                                formData.SysGroupQuery += item.GroupId.ToString();
                        }
                        else
                        {
                            //form query is false
                            if (!string.IsNullOrEmpty(formData.SysGroupQuery))
                            {
                                formData.SysGroupQuery = formData.SysGroupQuery.Replace(" ", "");
                                var sysGrpQueryArray = formData.SysGroupQuery.Split(',');
                                if (sysGrpQueryArray.Contains(item.GroupId.ToString()))
                                {
                                    sysGrpQueryArray = Array.FindAll(sysGrpQueryArray, x => x != item.GroupId.ToString());
                                    string newSysGrpQuery = string.Join(",", sysGrpQueryArray);
                                    formData.SysGroupQuery = newSysGrpQuery;
                                }
                            }
                        }

                        //update form data
                        formData.ModifiedBy = session.UserId;
                        formData.ModifiedOn = DateTime.Now;
                        _wfRepositoryManager.WfAppTypeRepository.Update(formData);
                        await _wfRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                return await Result<IEnumerable<FormsPermissionDtoVM>>.SuccessAsync(entities, "items updated successfully");
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<FormsPermissionDtoVM>>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }
    }
}
