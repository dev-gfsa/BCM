using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{
    public class BcmCrThreatsScenarioService : GenericQueryService<BcmCrThreatsScenario, BcmCrThreatsScenarioDto, BcmCrThreatsScenario>, IBcmCrThreatsScenarioService //BcmCrThreatsSource 
    {
        private readonly IBCMCRRepositoryManager _bCMCrScenarioRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrThreatsScenarioService(IQueryRepository<BcmCrThreatsScenario> queryRepository, IBCMCRRepositoryManager crScenarioRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrScenarioRepositoryManager = crScenarioRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrThreatsScenarioAddDto>> Add(BcmCrThreatsScenarioAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsScenarioAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrThreatsScenario>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.AddAndReturn(item);

                await _bCMCrScenarioRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrThreatsScenarioAddDto>(newEntity);


                return await Result<BcmCrThreatsScenarioAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrThreatsScenarioAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrThreatsScenarioEditDto>> Update(BcmCrThreatsScenarioEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsScenarioEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrThreatsScenarioEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.Update(item);

            try
            {
                await _bCMCrScenarioRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsScenarioEditDto>.SuccessAsync(_mapper.Map<BcmCrThreatsScenarioEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrThreatsScenarioEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsClassDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.Update(item);
            try
            {
                await _bCMCrScenarioRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsScenarioDto>.SuccessAsync(_mapper.Map<BcmCrThreatsScenarioDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsScenarioDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsScenarioDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrScenarioRepositoryManager.BcmCrThreatsScenarioRepository.Update(item);
            try
            {
                await _bCMCrScenarioRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsScenarioDto>.SuccessAsync(_mapper.Map<BcmCrThreatsScenarioDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsScenarioDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
