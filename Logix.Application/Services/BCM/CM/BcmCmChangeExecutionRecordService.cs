using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmChangeExecutionRecordService : GenericQueryService<BcmCmChangeExecutionRecord, BcmCmChangeExecutionRecordDto, BcmCmChangeExecutionRecordVw>, IBcmCmChangeExecutionRecordService
    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService _localizationService;
        public BcmCmChangeExecutionRecordService(IQueryRepository<BcmCmChangeExecutionRecord> queryRepository,
            IMapper mapper,
            IBCMChangeManagemntRepositoryManager RepositoryManager, ILocalizationService localizationService,
            ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this._localizationService = localizationService;
        }

        public async Task<IResult<BcmCmChangeExecutionRecordAddDto>> Add(BcmCmChangeExecutionRecordAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmChangeExecutionRecordAddDto>.FailAsync($"{_localizationService.GetMessagesResource("NULLEntity")} {GetType()}");

            try
            {
                var item = _mapper.Map<BcmCmChangeExecutionRecord>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;



                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmChangeExecutionRecordAddDto>(newEntity);


                return await Result<BcmCmChangeExecutionRecordAddDto>.SuccessAsync(entityMap, _localizationService.GetMessagesResource("AddedSuccessfully"));
            }
            catch (Exception exc)
            {

                return await Result<BcmCmChangeExecutionRecordAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.GetById(Id);
            if (item == null) return Result<BcmCmRequiredActionPlanDto>.Fail($"{_localizationService.GetMessagesResource("NoData")} {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmRequiredActionPlanDto>.SuccessAsync(_mapper.Map<BcmCmRequiredActionPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmRequiredActionPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmChangeExecutionRecordEditDto>> Update(BcmCmChangeExecutionRecordEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmChangeExecutionRecordEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmChangeExecutionRecordEditDto>.FailAsync($"{_localizationService.GetMessagesResource("NoData")} {entity}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmChangeExecutionRecordEditDto>.SuccessAsync(_mapper.Map<BcmCmChangeExecutionRecordEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmChangeExecutionRecordEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
