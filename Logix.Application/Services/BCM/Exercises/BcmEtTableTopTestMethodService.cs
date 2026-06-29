using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Excersise
{
    public class BcmEtTableTopTestMethodService : GenericQueryService<BcmEtTableTopTestMethod, BcmEtTableTopTestMethodDto, BcmEtTableTopTestMethodVw>, IBcmEtTableTopTestMethodService
    {

        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtTableTopTestMethodService(IQueryRepository<BcmEtTableTopTestMethod> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtTableTopTestMethodAddDto>> Add(BcmEtTableTopTestMethodAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var map = _mapper.Map<BcmEtTableTopTestMethod>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtTableTopTestMethodRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtTableTopTestMethodAddDto>.SuccessAsync(_mapper.Map<BcmEtTableTopTestMethodAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtTableTopTestMethodAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtTableTopTestMethodRepository.GetById(Id);
            if (result == null) return await Result<BcmEtTestsTypeDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtTableTopTestMethodRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopTestMethodDto>.SuccessAsync(_mapper.Map<BcmEtTableTopTestMethodDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopTestMethodDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtTableTopTestMethodEditDto>> Update(BcmEtTableTopTestMethodEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtTableTopTestMethodRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtTableTopTestMethodEditDto>.FailAsync($"There is no data that has{GetType()} this identifier : {entity.Id}");
            try
            {
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtTableTopTestMethodRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopTestMethodEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopTestMethodEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
