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
    public class BcmEtSimulationTestMethodService : GenericQueryService<BcmEtSimulationTestMethod, BcmEtSimulationTestMethodDto, BcmEtSimulationTestMethodVw>, IBcmEtSimulationTestMethodService

    {

        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public BcmEtSimulationTestMethodService(IQueryRepository<BcmEtSimulationTestMethod> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;


        }

        public async Task<IResult<BcmEtSimulationTestMethodAddDto>> Add(BcmEtSimulationTestMethodAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var map = _mapper.Map<BcmEtSimulationTestMethod>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtSimulationTestMethodRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtSimulationTestMethodAddDto>.SuccessAsync(_mapper.Map<BcmEtSimulationTestMethodAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtSimulationTestMethodAddDto>.FailAsync($"{ex.Message}");
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtSimulationTestMethodRepository.GetById(Id);
            if (result == null) return await Result<BcmEtSimulationTestMethodDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtSimulationTestMethodRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimulationTestMethodDto>.SuccessAsync(_mapper.Map<BcmEtSimulationTestMethodDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimulationTestMethodDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();


        }

        public async Task<IResult<BcmEtSimulationTestMethodEditDto>> Update(BcmEtSimulationTestMethodEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtSimulationTestMethodRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtSimulationTestMethodEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtSimulationTestMethodRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimulationTestMethodEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimulationTestMethodEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
