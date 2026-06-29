using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WF;
using Logix.Application.Helpers;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfApplicationService : GenericQueryService<WfApplication, WfApplicationDto, WfApplicationsVw>, IWfApplicationService
    {
        private readonly IWFRepositoryManager wFRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ISysConfigurationAppHelper sysConfigurationAppHelper;
        private readonly IMainRepositoryManager mainRepositoryManager;

        public WfApplicationService(IQueryRepository<WfApplication> queryRepository, IWFRepositoryManager wFRepositoryManager, IMapper mapper, ISessionHelper session, ISysConfigurationAppHelper sysConfigurationAppHelper, IMainRepositoryManager mainRepositoryManager) : base(queryRepository, mapper)
        {
            this.wFRepositoryManager = wFRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.sysConfigurationAppHelper = sysConfigurationAppHelper;
            this.mainRepositoryManager = mainRepositoryManager;
        }

        public async Task<IResult<WfApplicationDto>> Add(WfApplicationDto entity, CancellationToken cancellationToken = default)
        {
            string ReadBranchFromEmployee;
            int? branchId;
            string NumberingByYear;
            long? Application_Code;
            int? AppTypeId = 0;
            if (entity == null) return await Result<WfApplicationDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                ReadBranchFromEmployee = await sysConfigurationAppHelper.GetValue(155, 1);
                if (ReadBranchFromEmployee == "1")
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetOne(e => e.Id == entity.ApplicantsId);
                    if (investEmployees != null)
                    {
                        branchId = investEmployees.BranchId;
                    }

                }
                NumberingByYear = await sysConfigurationAppHelper.GetValue(166, 1);
                var getWFApplications = await wFRepositoryManager.WfApplicationRepository.GetAll();
                if (NumberingByYear == "1")
                {
                    var getWFApplicationsAfterCondition = getWFApplications.Where(e => DateHelper.StringToDate1(e.ApplicationDate).Year == DateHelper.StringToDate1(entity.ApplicationDate).Year);
                    Application_Code = (getWFApplicationsAfterCondition.Max(y => y.ApplicationCode) ?? 0) + 1;
                }
                else
                {
                    //var getWFApplicationsAfterCondition = getWFApplications.Where(e => DateHelper.StringToDate1(e.ApplicationDate).Year == DateHelper.StringToDate1(e.ApplicationDate).Year);
                    Application_Code = (getWFApplications.Max(y => y.ApplicationCode) ?? 0) + 1;
                }
                if (entity.ApplicationsTypeId != null)
                {
                    AppTypeId = entity.ApplicationsTypeId;
                }

                if (entity.StepId == 1)
                {
                    var getFromSteps = await wFRepositoryManager.WfStepRepository.GetAll(x => x.Id, x => x.IsDeleted == false && x.StepTypeId == 1);
                    var getFromStepsTransactions = await wFRepositoryManager.WfStepsTransactionRepository.GetAll(x => x.IsDeleted == false && x.SortNo == 1 && x.AppTypeId == AppTypeId);
                    // var finalResult = getFromStepsTransactions.Where(x=> getFromSteps.ToString().Contains(x.FromStepId));
                    if (getFromSteps.Any())
                    {
                        var finalResult = getFromStepsTransactions.Where(x => x.FromStepId != null && getFromSteps.Any(s => s.ToString().Contains(x.FromStepId)));
                        entity.StepId = Convert.ToInt32(finalResult.Select(x => x.FromStepId).FirstOrDefault());
                    }
                }
                var item = _mapper.Map<WfApplication>(entity);
                var newEntity = await wFRepositoryManager.WfApplicationRepository.AddAndReturn(item);

                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WfApplicationDto>(newEntity);


                return await Result<WfApplicationDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WfApplicationDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await wFRepositoryManager.WfApplicationRepository.GetById(Id);
            if (item == null) return Result<WfApplicationDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            wFRepositoryManager.WfApplicationRepository.Update(item);
            try
            {
                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WfApplicationDto>.SuccessAsync(_mapper.Map<WfApplicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WfApplicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await wFRepositoryManager.WfApplicationRepository.GetById(Id);
            if (item == null) return Result<WfApplicationDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            wFRepositoryManager.WfApplicationRepository.Update(item);
            try
            {
                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WfApplicationDto>.SuccessAsync(_mapper.Map<WfApplicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WfApplicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult<WfApplicationEditDto>> Update(WfApplicationEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }

}



