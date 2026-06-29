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
    public class BcmEtTableTopPersonsInvolvedService : GenericQueryService<BcmEtTableTopPersonsInvolved, BcmEtTableTopPersonsInvolvedDto, BcmEtTableTopPersonsInvolvedVw>, IBcmEtTableTopPersonsInvolvedService
    {

        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtTableTopPersonsInvolvedService(IQueryRepository<BcmEtTableTopPersonsInvolved> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtTableTopPersonsInvolvedAddDto>> Add(BcmEtTableTopPersonsInvolvedAddDto entity, CancellationToken cancellationToken = default)
        {


            try
            {

                var map = _mapper.Map<BcmEtTableTopPersonsInvolved>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;
                var item = await _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtTableTopPersonsInvolvedAddDto>.SuccessAsync(_mapper.Map<BcmEtTableTopPersonsInvolvedAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtTableTopPersonsInvolvedAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            var result = await _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.GetById(Id);
            if (result == null) return await Result<BcmEtTableTopPersonsInvolvedDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopPersonsInvolvedDto>.SuccessAsync(_mapper.Map<BcmEtTableTopPersonsInvolvedDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopPersonsInvolvedDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtTableTopPersonsInvolvedEditDto>> Update(BcmEtTableTopPersonsInvolvedEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtTableTopPersonsInvolvedEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {
                var chek = await _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.GetOne(c => c.IsDeleted == false && c.BcmPersonId == entity.BcmPersonId && c.TopTestMethodId == entity.TopTestMethodId && c.Designation == entity.Designation);
                if (chek != null)
                {
                    return await Result<BcmEtTableTopPersonsInvolvedEditDto>.FailAsync($"This relationship exists : {entity}");
                }
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtTableTopPersonsInvolvedRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopPersonsInvolvedEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopPersonsInvolvedEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }

        }
    }
}
