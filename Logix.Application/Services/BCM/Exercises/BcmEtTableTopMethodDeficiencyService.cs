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
    public class BcmEtTableTopMethodDeficiencyService : GenericQueryService<BcmEtTableTopMethodDeficiency, BcmEtTableTopMethodDeficiencyDto, BcmEtTableTopMethodDeficiencieVw>, IBcmEtTableTopMethodDeficiencyService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtTableTopMethodDeficiencyService(IQueryRepository<BcmEtTableTopMethodDeficiency> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtTableTopMethodDeficiencyAddDto>> Add(BcmEtTableTopMethodDeficiencyAddDto entity, CancellationToken cancellationToken = default)
        {

            try
            {
                var item = _mapper.Map<BcmEtTableTopMethodDeficiency>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmEtTableTopMethodDeficiencyRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (result == null) { return await Result<BcmEtTableTopMethodDeficiencyAddDto>.FailAsync($"Add failed {entity}"); }
                return await Result<BcmEtTableTopMethodDeficiencyAddDto>.SuccessAsync(_mapper.Map<BcmEtTableTopMethodDeficiencyAddDto>(result), "succeeded Add");
            }
            catch (Exception ex)
            {
                return await Result<BcmEtTableTopMethodDeficiencyAddDto>.FailAsync($"{ex.Message}, {GetType()}");
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtTableTopMethodDeficiencyRepository.GetById(Id);
                if (item == null) return await Result<BcmEtTableTopMethodDeficiencyDto>.FailAsync($"There is no data that has this identifier : {Id}");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmEtTableTopMethodDeficiencyRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopMethodDeficiencyDto>.SuccessAsync(_mapper.Map<BcmEtTableTopMethodDeficiencyDto>(item), "succeeded Deleted");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopMethodDeficiencyDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtTableTopMethodDeficiencyEditDto>> Update(BcmEtTableTopMethodDeficiencyEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtTableTopMethodDeficiencyRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmEtTableTopMethodDeficiencyEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtTableTopMethodDeficiencyRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopMethodDeficiencyEditDto>.SuccessAsync(entity, "succeeded Edit");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopMethodDeficiencyEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
