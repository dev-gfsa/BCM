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
    public class BcmCmStagesRequestService : GenericQueryService<BcmCmStagesRequest, BcmCmStagesRequestDto, BcmCmStagesRequest>, IBcmCmStagesRequestService
    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmStagesRequestService(IQueryRepository<BcmCmStagesRequest> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmStagesRequestAddDto>> Add(BcmCmStagesRequestAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmStagesRequestAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmStagesRequest>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmStagesRequestAddDto>(newEntity);


                return await Result<BcmCmStagesRequestAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmStagesRequestAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<BcmCmStagesRequestRepoer>>> BcmCmStagesRequestReport(CancellationToken cancellationToken = default)
        {
            var stages = await _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.GetAll(u => u.IsDeleted == false);
            var ExecutionRecord = await _ChangeManagemntrepositoryManager.BcmCmChangeExecutionRecordRepository.GetAll(x => x.IsDeleted == false);

            var result = stages
                  .GroupJoin(
                      ExecutionRecord,
                      s => s.Id,
                      a => a.RequestStagId,
                      (s, a) => new { s, numberrequest = a }
                  )
                  .Select(t => new BcmCmStagesRequestRepoer()
                  {
                      Id = t.s.Id,
                      Name = t.s.Name,
                      Color = t.s.Color,
                      Count = t.numberrequest.Count()
                  })
                  .OrderByDescending(r => r.Count)
                  .ToList();
            return await Result<IEnumerable<BcmCmStagesRequestRepoer>>.SuccessAsync(result, "records retrieved");
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            var item = await _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.GetById(Id);
            if (item == null) return Result<BcmCmStagesRequestDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmStagesRequestDto>.SuccessAsync(_mapper.Map<BcmCmStagesRequestDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmStagesRequestDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmStagesRequestEditeDto>> Update(BcmCmStagesRequestEditeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmStagesRequestEditeDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmStagesRequestEditeDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmStagesRequestRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmStagesRequestEditeDto>.SuccessAsync(_mapper.Map<BcmCmStagesRequestEditeDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmStagesRequestEditeDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
