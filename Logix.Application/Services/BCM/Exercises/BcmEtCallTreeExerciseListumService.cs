using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListumService : GenericQueryService<BcmEtCallTreeExerciseListum, BcmEtCallTreeExerciseListumDto, BcmEtCallTreeExerciseListAVw>, IBcmEtCallTreeExerciseListumService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtCallTreeExerciseListumService(IQueryRepository<BcmEtCallTreeExerciseListum> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtCallTreeExerciseListumAddDto>> Add(BcmEtCallTreeExerciseListumAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var itema = new BcmEtCallTreeExerciseListum()
                {
                    BcmEmpId = entity.BcmEmpId,
                    TimeOfContact = entity.TimeOfContact,
                    ContactMethod = entity.ContactMethod,
                    ContactNumber = entity.ContactNumber,
                    CauseOfFailure = entity.CauseOfFailure,
                    CallTreeExerciseMethodId = entity.CallTreeExerciseMethodId,
                    IsDeleted = false,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow


                };

                var map = _mapper.Map<BcmEtCallTreeExerciseListum>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtCallTreeExerciseListumRepository.AddAndReturn(itema);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtCallTreeExerciseListumAddDto>.SuccessAsync(_mapper.Map<BcmEtCallTreeExerciseListumAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtCallTreeExerciseListumAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtCallTreeExerciseListumRepository.GetById(Id);
            if (result == null) return await Result<BcmEtCallTreeExerciseListumDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtCallTreeExerciseListumRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCallTreeExerciseListumDto>.SuccessAsync(_mapper.Map<BcmEtCallTreeExerciseListumDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtCallTreeExerciseListumDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtCallTreeExerciseListumEditDto>> Update(BcmEtCallTreeExerciseListumEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtCallTreeExerciseListumRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtCallTreeExerciseListumEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                var itema = new BcmEtCallTreeExerciseListum()
                {
                    Id = item.Id,
                    BcmEmpId = entity.BcmEmpId,
                    TimeOfContact = entity.TimeOfContact,
                    ContactMethod = entity.ContactMethod,
                    ContactNumber = entity.ContactNumber,
                    CauseOfFailure = entity.CauseOfFailure,
                    CallTreeExerciseMethodId = entity.CallTreeExerciseMethodId,
                    IsDeleted = false,
                    ModifiedBy = session.UserId,
                    ModifiedOn = DateTime.UtcNow


                };

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtCallTreeExerciseListumRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCallTreeExerciseListumEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtCallTreeExerciseListumEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
