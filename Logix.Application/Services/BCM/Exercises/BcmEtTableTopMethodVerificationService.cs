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
    public class BcmEtTableTopMethodVerificationService : GenericQueryService<BcmEtTableTopMethodVerification, BcmEtTableTopMethodVerificationDto, BcmEtTableTopMethodVerificationVw>, IBcmEtTableTopMethodVerificationService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtTableTopMethodVerificationService(IQueryRepository<BcmEtTableTopMethodVerification> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtTableTopMethodVerificationAddDto>> Add(BcmEtTableTopMethodVerificationAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = _mapper.Map<BcmEtTableTopMethodVerification>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmEtTableTopMethodVerificationRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (result == null) { return await Result<BcmEtTableTopMethodVerificationAddDto>.FailAsync($"Add failed {entity}"); }
                return await Result<BcmEtTableTopMethodVerificationAddDto>.SuccessAsync(_mapper.Map<BcmEtTableTopMethodVerificationAddDto>(result), "succeeded Add");
            }
            catch (Exception ex)
            {
                return await Result<BcmEtTableTopMethodVerificationAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtTableTopMethodVerificationRepository.GetById(Id);
                if (item == null) return await Result<BcmEtTableTopMethodVerificationDto>.FailAsync($"There is no data that has this identifier : {Id}");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmEtTableTopMethodVerificationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopMethodVerificationDto>.SuccessAsync(_mapper.Map<BcmEtTableTopMethodVerificationDto>(item), "succeeded Deleted");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopMethodVerificationDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtTableTopMethodVerificationEditDto>> Update(BcmEtTableTopMethodVerificationEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtTableTopMethodVerificationRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmEtTableTopMethodVerificationEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtTableTopMethodVerificationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopMethodVerificationEditDto>.SuccessAsync(entity, "succeeded Edit");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopMethodVerificationEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
