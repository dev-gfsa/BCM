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
    public class BcmEtSimtestReviewCommentService : GenericQueryService<BcmEtSimtestReviewComment, BcmEtSimtestReviewCommentDto, BcmEtSimtestReviewCommentVw>, IBcmEtSimtestReviewCommentService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtSimtestReviewCommentService(IQueryRepository<BcmEtSimtestReviewComment> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtSimtestReviewCommentAddDto>> Add(BcmEtSimtestReviewCommentAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var map = _mapper.Map<BcmEtSimtestReviewComment>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtSimtestReviewCommentRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtSimtestReviewCommentAddDto>.SuccessAsync(_mapper.Map<BcmEtSimtestReviewCommentAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtSimtestReviewCommentAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtSimtestReviewCommentRepository.GetById(Id);
            if (result == null) return await Result<BcmEtSimtestReviewCommentDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtSimtestReviewCommentRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimtestReviewCommentDto>.SuccessAsync(_mapper.Map<BcmEtSimtestReviewCommentDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimtestReviewCommentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtSimtestReviewCommentEditDto>> Update(BcmEtSimtestReviewCommentEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtSimtestReviewCommentRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtSimtestReviewCommentEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtSimtestReviewCommentRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimtestReviewCommentEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimtestReviewCommentEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
