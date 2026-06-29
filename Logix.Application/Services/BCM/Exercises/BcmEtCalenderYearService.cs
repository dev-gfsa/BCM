using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Exercises
{
    public class BcmEtCalenderYearService : GenericQueryService<BcmEtCalenderYear, BcmEtCalenderYearDto, BcmEtCalenderYear>, IBcmEtCalenderYearService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtCalenderYearService(IQueryRepository<BcmEtCalenderYear> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtCalenderYearAddDto>> Add(BcmEtCalenderYearAddDto entity, CancellationToken cancellationToken = default)
        {

            try
            {

                var map = _mapper.Map<BcmEtCalenderYear>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtCalenderYearRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtCalenderYearAddDto>.SuccessAsync(_mapper.Map<BcmEtCalenderYearAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtCalenderYearAddDto>.FailAsync($"{ex.Message}");
            }

        }





        public async Task<IResult> IsActive(long id, CancellationToken cancellationToken = default)
        {

            var result = await _repositoryManager.BcmEtCalenderYearRepository.GetById(id);
            if (result == null) return await Result<object>.FailAsync($"There is no data that has this identifier : {id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                if (result.IsActive == 0)
                {
                    result.IsActive = 1;
                }
                else
                {
                    result.IsActive = 0;
                }

                _repositoryManager.BcmEtCalenderYearRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCalenderYearDto>.SuccessAsync(_mapper.Map<BcmEtCalenderYearDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtCalenderYearDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtCalenderYearRepository.GetById(Id);
            if (result == null) return await Result<object>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtCalenderYearRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCalenderYearDto>.SuccessAsync(_mapper.Map<BcmEtCalenderYearDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtCalenderYearDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtCalenderYearEditeDto>> Update(BcmEtCalenderYearEditeDto entity, CancellationToken cancellationToken = default)
        {

            var item = await _repositoryManager.BcmEtCalenderYearRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtCalenderYearEditeDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtCalenderYearRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCalenderYearEditeDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtCalenderYearEditeDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


    }
}
