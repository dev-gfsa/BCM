using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpTestsExerciseService : GenericQueryService<BcmCmpTestsExercise, BcmCmpTestsExerciseDto, BcmCmpTestsExercisesVw>, IBcmCmpTestsExerciseService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpTestsExerciseService(IQueryRepository<BcmCmpTestsExercise> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpTestsExerciseAddDto>> Add(BcmCmpTestsExerciseAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpTestsExerciseAddDto>.FailAsync($"failed add ,{GetType()},the passed entity is NULL !!!.");
            try
            {
                var find = await _repositoryManager.BcmCmpTestsExerciseRepository.GetOne(u => u.IsDeleted == false && u.BcmCmpPlanId == entity.BcmCmpPlanId && u.BcmEtExerciseId == entity.BcmEtExerciseId);
                if (find != null)
                {
                    return await Result<BcmCmpTestsExerciseAddDto>.FailAsync($"This relationship exists : {entity}");
                }

                var map = _mapper.Map<BcmCmpTestsExercise>(entity);
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;
                map.IsDeleted = false;
                var item = await _repositoryManager.BcmCmpTestsExerciseRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (item == null) return await Result<BcmCmpTestsExerciseAddDto>.FailAsync($"failure Add ");

                var NewMap = _mapper.Map<BcmCmpTestsExerciseAddDto>(item);
                return await Result<BcmCmpTestsExerciseAddDto>.SuccessAsync(NewMap);

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpTestsExerciseAddDto>.FailAsync($"Exception in add ,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _repositoryManager.BcmCmpTestsExerciseRepository.GetById(Id);
                if (item == null) return await Result.FailAsync($"There is no item that has this identifier ,{Id} ");
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                item.IsDeleted = true;
                _repositoryManager.BcmCmpTestsExerciseRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpTestsExerciseDto>(item);
                return await Result<BcmCmpTestsExerciseDto>.SuccessAsync($"succeeded Deleted {MapResult}");

            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync($"Exception Remove ==== {ex.Message} =====");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpTestsExerciseEditDto>> Update(BcmCmpTestsExerciseEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpTestsExerciseEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpTestsExerciseRepository.GetById(id);
                if (item == null) return await Result<BcmCmpTestsExerciseEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                _repositoryManager.BcmCmpTestsExerciseRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpTestsExerciseEditDto>(item);
                return await Result<BcmCmpTestsExerciseEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpTestsExerciseEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }
        }
    }
}
