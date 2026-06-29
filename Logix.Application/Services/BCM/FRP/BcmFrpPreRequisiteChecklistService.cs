using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.FRP;
using Logix.Application.Wrapper;

using Logix.Domain.BCM.FRP;

namespace Logix.Application.Services.BCM.FRP

{
    public class BcmFrpPreRequisiteChecklistService : GenericQueryService<BcmFrpPreRequisiteChecklist, BcmFrpPreRequisiteChecklistDto, BcmFrpPreRequisiteChecklistVw>, IBcmFrpPreRequisiteChecklistService //BcmFrpPreRequisiteChecklist 
    {
        private readonly IBCMFRPRepositoryManager _bcmFRPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmFrpPreRequisiteChecklistService(IQueryRepository<BcmFrpPreRequisiteChecklist> queryRepository, IBCMFRPRepositoryManager frpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmFRPRepositoryManager = frpRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmFrpPreRequisiteChecklistDto>> Add(BcmFrpPreRequisiteChecklistDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpPreRequisiteChecklistDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmFrpPreRequisiteChecklist>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.AddAndReturn(item);

                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmFrpPreRequisiteChecklistDto>(newEntity);


                return await Result<BcmFrpPreRequisiteChecklistDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmFrpPreRequisiteChecklistDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmFrpPreRequisiteChecklistEditDto>> Update(BcmFrpPreRequisiteChecklistEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpPreRequisiteChecklistEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmFrpPreRequisiteChecklistEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.Update(item);

            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpPreRequisiteChecklistEditDto>.SuccessAsync(_mapper.Map<BcmFrpPreRequisiteChecklistEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmFrpPreRequisiteChecklistEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.GetById(Id);
            if (item == null) return Result<BcmFrpPreRequisiteChecklistDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpPreRequisiteChecklistDto>.SuccessAsync(_mapper.Map<BcmFrpPreRequisiteChecklistDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpPreRequisiteChecklistDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.GetById(Id);
            if (item == null) return Result<BcmFrpPreRequisiteChecklistDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpPreRequisiteChecklistRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpPreRequisiteChecklistDto>.SuccessAsync(_mapper.Map<BcmFrpPreRequisiteChecklistDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpPreRequisiteChecklistDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

