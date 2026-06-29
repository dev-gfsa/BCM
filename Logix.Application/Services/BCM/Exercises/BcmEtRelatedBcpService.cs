using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Excersise;

namespace Logix.Application.Services.BCM.Exercises
{
    public class BcmEtRelatedBcpService : GenericQueryService<BcmEtRelatedBcp, BcmEtRelatedBcpDto, BcmEtRelatedBcpVw>, IBcmEtRelatedBcpService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtRelatedBcpService(IQueryRepository<BcmEtRelatedBcp> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtRelatedBcpAddDto>> Add(BcmEtRelatedBcpAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var ck = await _repositoryManager.BcmEtRelatedBcpRepository.GetOne(u => u.IsDeleted == false && u.EtExerciseId == entity.EtExerciseId && u.Bcpidd == entity.Bcpidd);
                if (ck != null) return await Result<BcmEtRelatedBcpAddDto>.FailAsync($"This relationship exists : {entity}");
                var map = _mapper.Map<BcmEtRelatedBcp>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtRelatedBcpRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtRelatedBcpAddDto>.SuccessAsync(_mapper.Map<BcmEtRelatedBcpAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtRelatedBcpAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtRelatedBcpRepository.GetById(Id);
            if (result == null) return await Result<BcmEtRelatedBcpAddDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtRelatedBcpRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtRelatedBcpDto>.SuccessAsync(_mapper.Map<BcmEtRelatedBcpDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtRelatedBcpAddDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtRelatedBcpEditDto>> Update(BcmEtRelatedBcpEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtRelatedBcpRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtRelatedBcpEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                var ck = await _repositoryManager.BcmEtRelatedBcpRepository.GetOne(u => u.IsDeleted == false && u.EtExerciseId == entity.EtExerciseId && u.Bcpidd == entity.Bcpidd);
                if (ck != null) return await Result<BcmEtRelatedBcpEditDto>.FailAsync($"This relationship exists : {entity}");
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtRelatedBcpRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtRelatedBcpEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtRelatedBcpEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
