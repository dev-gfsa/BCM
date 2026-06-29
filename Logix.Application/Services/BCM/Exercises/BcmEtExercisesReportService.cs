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
    public class BcmEtExercisesReportService : GenericQueryService<BcmEtExercisesReport, BcmEtExercisesReportDto, BcmEtExercisesReportVw>, IBcmEtExercisesReportService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtExercisesReportService(IQueryRepository<BcmEtExercisesReport> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtExercisesReportAddDto>> Add(BcmEtExercisesReportAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var map = _mapper.Map<BcmEtExercisesReport>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtExercisesReportRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtExercisesReportAddDto>.SuccessAsync(_mapper.Map<BcmEtExercisesReportAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtExercisesReportAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtExercisesReportRepository.GetById(Id);
            if (result == null) return await Result<BcmEtExercisesReportDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtExercisesReportRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExercisesReportDto>.SuccessAsync(_mapper.Map<BcmEtExercisesReportDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtExercisesReportDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmEtExercisesReportEditDto>> Update(BcmEtExercisesReportEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtExercisesReportRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtExercisesReportEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtExercisesReportRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExercisesReportEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtExercisesReportEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
