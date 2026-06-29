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
    public class BcmCmApprovalSateService : GenericQueryService<BcmCmApprovalSate, BcmCmApprovalSateDto, BcmCmApprovalSate>, IBcmCmApprovalSateService

    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmApprovalSateService(IQueryRepository<BcmCmApprovalSate> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmApprovalSateAddDto>> Add(BcmCmApprovalSateAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmApprovalSateAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmApprovalSate>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmApprovalSateAddDto>(newEntity);


                return await Result<BcmCmApprovalSateAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmApprovalSateAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<BcmCmApprovalSateRepo>>> BCM_CM_ApprovalSateReport(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.BCM_CM_ApprovalSateReport();


                if (items == null) return await Result<IEnumerable<BcmCmApprovalSateRepo>>.FailAsync("No Data Found");


                return await Result<IEnumerable<BcmCmApprovalSateRepo>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<BcmCmApprovalSateRepo>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.GetById(Id);
            if (item == null) return Result<BcmCmApprovalSateDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmApprovalSateDto>.SuccessAsync(_mapper.Map<BcmCmApprovalSateDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmApprovalSateDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmApprovalSateEditDto>> Update(BcmCmApprovalSateEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmApprovalSateEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmApprovalSateEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmApprovalSateRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmApprovalSateEditDto>.SuccessAsync(_mapper.Map<BcmCmApprovalSateEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmApprovalSateEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

