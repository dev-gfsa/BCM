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
    public class BcmEtCallTreeExerciseListBService : GenericQueryService<BcmEtCallTreeExerciseListB, BcmEtCallTreeExerciseListBDto, BcmEtCallTreeExerciseListBVw>, IBcmEtCallTreeExerciseListBService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtCallTreeExerciseListBService(IQueryRepository<BcmEtCallTreeExerciseListB> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtCallTreeExerciseListBAddDto>> Add(BcmEtCallTreeExerciseListBAddDto entity, CancellationToken cancellationToken = default)
        {

            try
            {

                var tem = new BcmEtCallTreeExerciseListB()
                {

                    BcmEmpId = entity.BcmEmpId,
                    StartTime = entity.StartTime,
                    EndTime = entity.EndTime,
                    Startdate = entity.Startdate,
                    CallTreeExerciseMethodId = entity.CallTreeExerciseMethodId,
                    ElapseTime = entity.ElapseTime,
                    IsDeleted = false,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow,
                };


                //var map = _mapper.Map<BcmEtSequenceActionSimulation>(entity);
                //map.IsDeleted = false;
                //map.CreatedBy = session.UserId;
                //map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtCallTreeExerciseListBRepository.AddAndReturn(tem);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtCallTreeExerciseListBAddDto>.SuccessAsync(_mapper.Map<BcmEtCallTreeExerciseListBAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtCallTreeExerciseListBAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtCallTreeExerciseListBRepository.GetById(Id);
            if (result == null) return await Result<BcmEtCallTreeExerciseListBDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                var tem = new BcmEtCallTreeExerciseListB()
                {

                    BcmEmpId = result.BcmEmpId,
                    StartTime = result.StartTime,
                    EndTime = result.EndTime,
                    CallTreeExerciseMethodId = result.CallTreeExerciseMethodId,
                    ElapseTime = result.ElapseTime,
                    IsDeleted = true,
                    ModifiedBy = session.UserId,
                    ModifiedOn = DateTime.UtcNow,



                };

                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtCallTreeExerciseListBRepository.Update(tem);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCallTreeExerciseListBDto>.SuccessAsync(_mapper.Map<BcmEtCallTreeExerciseListBDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtCallTreeExerciseListBDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtCallTreeExerciseListBEditDto>> Update(BcmEtCallTreeExerciseListBEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtCallTreeExerciseListBRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtCallTreeExerciseListBEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                var strad = item.Startdate;

                _mapper.Map(entity, item);
                item.Startdate = strad;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtCallTreeExerciseListBRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCallTreeExerciseListBEditDto>.SuccessAsync(_mapper.Map<BcmEtCallTreeExerciseListBEditDto>(item), $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtCallTreeExerciseListBEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

