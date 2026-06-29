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
    public class BcmCmActionPlanDetailService : GenericQueryService<BcmCmActionPlanDetail, BcmCmActionPlanDetailDto, BcmCmActionPlanDetailsVw>, IBcmCmActionPlanDetailService

    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmActionPlanDetailService(IQueryRepository<BcmCmActionPlanDetail> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmActionPlanDetailAddDto>> Add(BcmCmActionPlanDetailAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmActionPlanDetailAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmActionPlanDetail>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmActionPlanDetailAddDto>(newEntity);


                return await Result<BcmCmActionPlanDetailAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmActionPlanDetailAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.GetById(Id);
            if (item == null) return Result<BcmCmActionPlanDetailDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmActionPlanDetailDto>.SuccessAsync(_mapper.Map<BcmCmActionPlanDetailDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmActionPlanDetailDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmActionPlanDetailEditDto>> Update(BcmCmActionPlanDetailEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmActionPlanDetailEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmActionPlanDetailEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmActionPlanDetailRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmActionPlanDetailEditDto>.SuccessAsync(_mapper.Map<BcmCmActionPlanDetailEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmActionPlanDetailEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
