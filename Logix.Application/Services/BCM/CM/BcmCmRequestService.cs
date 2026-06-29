using AutoMapper;
using Castle.Components.DictionaryAdapter.Xml;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;
using Logix.Domain.BCM.Main;
using static Dapper.SqlMapper;


namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmRequestService : GenericQueryService<BcmCmRequest, BcmCmRequestDto, BcmCmRequestVw>, IBcmCmRequestService

    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IBCMMainRepositoryManager _CMainrepositoryManager;
        private readonly IBCMFrameworkRepositoryManager bCMFrameworkRepositoryManager;

        private readonly IMainRepositoryManager _MainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly IQueryRepository<BcmCmRequest> queryRepository;

        public BcmCmRequestService(IQueryRepository<BcmCmRequest> queryRepository, IBCMFrameworkRepositoryManager bCMFrameworkRepositoryManager, IMainRepositoryManager mainRepositoryManager, IBCMMainRepositoryManager bCMMainRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.queryRepository = queryRepository;
            this._CMainrepositoryManager = bCMMainRepository;
            this._MainRepositoryManager = mainRepositoryManager;
            this.bCMFrameworkRepositoryManager = bCMFrameworkRepositoryManager;
        }

        public async Task<IResult<BcmCmRequestAddDto>> Add(BcmCmRequestAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmRequestAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmRequest>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.BcmCmStagesRequestId = 1;
                if(item.BcmCmApprovalSateId==null || item.BcmCmApprovalSateId == 0)
                {
                    item.BcmCmApprovalSateId = 1;
                }
                
                item.IsDeleted = false;


                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmRequestAddDto>(newEntity);


                return await Result<BcmCmRequestAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmRequestAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<BcmCmApprovalSateCharts>>> BcmCmApprovalSateCharts(CancellationToken cancellationToken = default)
        {
            try
            {


                var approvalSate = await _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.GetAll(u => u.IsDeleted == false);
                var Request = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetAll(u => u.IsDeleted == false);



                if (!approvalSate.Any() || !Request.Any())
                    return await Result<IEnumerable<BcmCmApprovalSateCharts>>.SuccessAsync(new List<BcmCmApprovalSateCharts>(), "No records found");



                var result = approvalSate.GroupJoin(
                        Request,
                        s => s.Value,
                        a => a.BcmCmApprovalSateId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BcmCmApprovalSateCharts
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count(),
                        Value = t.s.Value

                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BcmCmApprovalSateCharts>>.SuccessAsync(result, "Records retrieved successfully");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BcmCmApprovalSateCharts>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<BcmCmStagesRequesCharts>>> BcmCmStagesRequesCharts(CancellationToken cancellationToken = default)
        {
            try
            {


                var stagesReques = await _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.GetAll(u => u.IsDeleted == false);
                var changeExecutionRecord = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.GetAll(u => u.IsDeleted == false);



                if (!stagesReques.Any() || !changeExecutionRecord.Any())
                    return await Result<IEnumerable<BcmCmStagesRequesCharts>>.SuccessAsync(new List<BcmCmStagesRequesCharts>(), "No records found");



                var result = stagesReques.GroupJoin(
                        changeExecutionRecord,
                        s => s.Id,
                        a => a.RequestStagId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BcmCmStagesRequesCharts
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BcmCmStagesRequesCharts>>.SuccessAsync(result, "Records retrieved successfully");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BcmCmStagesRequesCharts>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<string>> changerequest(RequestAddDto objec, CancellationToken cancellationToken = default)
        {
            await _ChangeManagemntrepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var request = new BcmCmRequest()
                {
                    Title = objec.Title,
                    InitiatedBy = session.EmpId,
                    DepartmentBy = objec.DepartmentBy,
                    Benefit = objec.Benefit,
                    Reason = objec.Reason,
                    Purpose = objec.Purpose,
                    RequestDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    RequestDescription = objec.RequestDescription,
                    BcmCmApprovalSateId = 1,
                    Alternate = objec.Alternate,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsDeleted = false,
                };
                var requestadd = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.AddAndReturn(request);
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var analysisrequest = new BcmCmChangeRequestImpactAnalysis()
                {
                    ChgRequestId = requestadd.Id,
                    EstimatedCost = objec.EstimatedCost,
                    EstimatedTime = objec.EstimatedTime,
                    RequestChangeType = objec.RequestChangeType,
                    ImpactIfNotImplemented = objec.ImpactIfNotImplemented,
                    Risks = objec.Risks,
                    ApprovalState = 1,
                    ResourceRequired = objec.ResourceRequired,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsDeleted = false,

                };
                var addanalysisrequest = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.AddAndReturn(analysisrequest);
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                //var actionPlan = new BcmCmRequiredActionPlan()
                //{
                //    Name=objec.actionPlan.Name,
                //    Description=objec.actionPlan.Description,
                //    RequestId = requestadd.Id,
                //    IsDeleted= false,
                //    CreatedBy= session.UserId,
                //    CreatedOn = DateTime.UtcNow,


                //  };

                //var addactionPlan = await _ChangeManagemntrepositoryManager.BcmCmRequiredActionPlanRepository.AddAndReturn(actionPlan);
                //await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                ////var item = _mapper.Map<BcmCmActionPlanDetail>(entity);
                //List<BcmCmActionPlanDetail> listActionPlanDetail = new List<BcmCmActionPlanDetail>();
                //foreach (var itemedit in objec.bcmCmActionPlanDetail)
                //{
                //    var item = _mapper.Map<BcmCmActionPlanDetail>(itemedit);
                //    item.IsDeleted = false;
                //    item.BcmCmActionPlanId=addactionPlan.Id;
                //    item.CreatedBy = session.UserId;
                //    item.CreatedOn = DateTime.UtcNow;
                //    listActionPlanDetail.Add(item);
                //}
                //var AddlistActionPlanDetail = await _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.Addlist(listActionPlanDetail);
                //await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                //var item = _mapper.Map<BcmCmAffectedDocument>(entity);

                List<BcmCmAffectedDocument> listdocument = new List<BcmCmAffectedDocument>();
                foreach (var documentedit in objec.bcmDocument)
                {
                    var document = _mapper.Map<BcmCmAffectedDocument>(documentedit);
                    document.IsDeleted = false;
                    document.ChgRequestId = requestadd.Id;
                    document.CreatedBy = session.UserId;
                    document.CreatedOn = DateTime.UtcNow;
                    listdocument.Add(document);
                }
                var docmuntlist = await _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.Addlist(listdocument);
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<string>.SuccessAsync($" Successfully add changerequest{objec.Id}");
            }
            catch (Exception ex)
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return await Result<string>.FailAsync($"{ex.Message}");

            }
        }

       
        public async Task<IResult<IEnumerable<BcmCmApprovalVw>>> GetApprovalVw(long id)
        {

            var result = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetApproval(id);

            try
            {
                return await Result<IEnumerable<BcmCmApprovalVw>>.SuccessAsync(result, "Item Get successfully");
            }
            catch (Exception exp)
            {

                return await Result<IEnumerable<BcmCmApprovalVw>>.FailAsync($"EXP in Get at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }


        }

        public async Task<IResult<RequestDetailsVw>> GetRequestDetails(long requestId, CancellationToken cancellationToken = default)
        {
            var item = await queryRepository.GetOneFrom<RequestDetailsVw>(x => x.Id == requestId  && x.IsDeleted == false);

            if (item == null) return await Result<RequestDetailsVw>.FailAsync($"--- there is no Data with this id: {requestId}---");

            try
            {
                return await Result<RequestDetailsVw>.SuccessAsync(item, "Item Get successfully");
            }
            catch (Exception exp)
            {

                return await Result<RequestDetailsVw>.FailAsync($"EXP in Get at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetById(Id);
            if (item == null) return Result<BcmCmRequestDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmRequestRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmRequestDto>.SuccessAsync(_mapper.Map<BcmCmRequestDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmRequestDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        public async Task<IResult<Boolean>> StateApproval(BcmCmStateApproval ob, CancellationToken cancellationToken = default)
        {
            var request = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetById(ob.RequesId);
            if (request == null)
            {
               return await Result<Boolean>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");
            }
            await _ChangeManagemntrepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
            var analysis = await _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.GetOne(f => f.ChgRequestId == ob.RequesId);
            analysis.ApprovalState = ob.StateId;
            analysis.ApprovedBy = session.EmpId;

            _ChangeManagemntrepositoryManager.BcmCmChangeRequestImpactAnalysisRepository.Update(analysis);
            await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

            var ChangeExecution = new BcmCmChangeExecutionRecord();
            ChangeExecution.StageChangJustification = ob.StageChangJustification;
            ChangeExecution.ExecutedChanges = ob.ExecutedChanges;
            ChangeExecution.ChgRequestId = ob.RequesId;
            ChangeExecution.RequestStagId = ob.StateId;
            ChangeExecution.EffectiveDate = DateTime.Now.ToString("yyyy-MM-dd");
            ChangeExecution.VerifiedBy = session.EmpId;
            ChangeExecution.CreatedBy = session.UserId;
            ChangeExecution.CreatedOn = DateTime.Now;
            ChangeExecution.IsDeleted = false;

            var Approval = new BcmCmApproval();
            Approval.RequeStagesId = ob.StateId;
            Approval.RequestId = ob.RequesId;
            Approval.EmployeeId = session.EmpId;
            Approval.EventDate = DateTime.Now.ToString("yyyy-MM-dd");
            Approval.CreatedBy = session.UserId;
            Approval.CreatedOn = DateTime.Now;
            Approval.IsDeleted = false;
            Approval.Nots = ob.StageChangJustification;

            var add = await _ChangeManagemntrepositoryManager.BcmCmApprovalRepository.AddAndReturn(Approval);
            await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync();


            var itemchang = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.AddAndReturn(ChangeExecution);
            await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
            var empl = await _MainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == session.UserId);
            int ActivityLogId =0 ;
            if (request.InitiatedBy != session.EmpId)
            { 
                var userset = await _MainRepositoryManager.SysUserRepository.GetOne(x => x.EmpId == request.InitiatedBy);
               
                
                    
                
                
                    ActivityLogId =session.EmpId;
                
               

            }
            else
            {
                ActivityLogId=session.EmpId;
            }
            
           

            //if (userset == null)
            //{
            //    return await Result<Boolean>.FailAsync("الموظف  ليس لدية حساب  ");
            //}


            string approv = "";
            if (ob.StateId == 2)
            {
                approv = "بلموافقة على طلبك";
            }
            else if (ob.StateId == 3)
            {
                approv = "برفظ طلبك0";

            }
            else
            {
                approv = "قام بقبول الطلب واحالتة الى التنفيد";
            }

            var notification = new BcmNotification();

            notification.MsgTxt = "قام" + "" + empl.UserFullname + "" + approv;
            notification.UserId = session.UserId;
            notification.Url = "change_management/request_list";
            notification.ActivityLogId = ActivityLogId;
            notification.CreatedBy = session.UserId;
            notification.CreatedOn = DateTime.Now;




            await _CMainrepositoryManager.BcmNotificationRepository.Add(notification);
            await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
            request.BcmCmApprovalSateId = ob.StateId;
            try
            {

                _ChangeManagemntrepositoryManager.BcmCmRequestRepository.Update(request);
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);


                await _ChangeManagemntrepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<Boolean>.SuccessAsync(true, "request Approval successfully");
            }
            catch (Exception exp)
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<Boolean>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmCmRequestEditDto>> StateUpdate(long requsetId ,long stateId,CancellationToken cancellationToken = default)
        {
          

            var item = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetById(requsetId);

            if (item == null) return await Result<BcmCmRequestEditDto>.FailAsync($"--- there is no Data with this id: {requsetId}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            item.BcmCmStagesRequestId = stateId;

            _ChangeManagemntrepositoryManager.BcmCmRequestRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmRequestEditDto>.SuccessAsync(_mapper.Map<BcmCmRequestEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in UpdateState at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmRequestEditDto>.FailAsync($"EXP in UpdateState at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmCmRequestEditDto>> Update(BcmCmRequestEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmRequestEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmRequestRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmRequestEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmRequestRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmRequestEditDto>.SuccessAsync(_mapper.Map<BcmCmRequestEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmRequestEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


    }
}
