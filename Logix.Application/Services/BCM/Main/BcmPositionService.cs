using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmPositionService : GenericQueryService<BcmPosition, BcmPositionDto, BcmPosition>, IBcmPositionService //Position 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmPositionService(IQueryRepository<BcmPosition> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmPositionAddDto>> Add(BcmPositionAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmPositionAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmPosition>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmPositionRepository.AddAndReturn(item);

                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmPositionAddDto>(newEntity);


                return await Result<BcmPositionAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmPositionAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmPositionEditDto>> Update(BcmPositionEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmPositionEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmPositionRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmPositionEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmPositionRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPositionEditDto>.SuccessAsync(_mapper.Map<BcmPositionEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmPositionEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmPositionRepository.GetById(Id);
            if (item == null) return Result<BcmPositionDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmPositionRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPositionDto>.SuccessAsync(_mapper.Map<BcmPositionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmPositionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmPositionRepository.GetById(Id);
            if (item == null) return Result<BcmPositionDto>.Fail($"--- there is no Data with this id: {Id}---");

            var parent = await _bCMMainRepositoryManager.BcmPositionRepository.GetOne(p => p.ParentId == Id); ;
            if (parent != null) return Result<BcmPositionDto>.Fail($"--- there is related Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmPositionRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPositionDto>.SuccessAsync(_mapper.Map<BcmPositionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmPositionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
