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


    public class BcmCrCrisesResponseTeamService : GenericQueryService<BcmCrCrisesResponseTeam, BcmCrCrisesResponseTeamDto, BcmCrCrisesResponseTeamVw>, IBcmCrCrisesResponseTeamService //BcmCrCrisesResponseTeam 
    {
        private readonly IBCMCRRepositoryManager _bcmCrReTeamRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrCrisesResponseTeamService(IQueryRepository<BcmCrCrisesResponseTeam> queryRepository, IBCMCRRepositoryManager crResTeamRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCrReTeamRepositoryManager = crResTeamRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrCrisesResponseTeamAddDto>> Add(BcmCrCrisesResponseTeamAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrCrisesResponseTeamAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrCrisesResponseTeam>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.AddAndReturn(item);

                await _bcmCrReTeamRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrCrisesResponseTeamAddDto>(newEntity);


                return await Result<BcmCrCrisesResponseTeamAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrCrisesResponseTeamAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrCrisesResponseTeamEditDto>> Update(BcmCrCrisesResponseTeamEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrCrisesResponseTeamEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrCrisesResponseTeamEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.Update(item);

            try
            {
                await _bcmCrReTeamRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrCrisesResponseTeamEditDto>.SuccessAsync(_mapper.Map<BcmCrCrisesResponseTeamEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrCrisesResponseTeamEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.GetById(Id);
            if (item == null) return Result<BcmCrCrisesResponseTeamDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.Update(item);
            try
            {
                await _bcmCrReTeamRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrCrisesResponseTeamDto>.SuccessAsync(_mapper.Map<BcmCrCrisesResponseTeamDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrCrisesResponseTeamDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.GetById(Id);
            if (item == null) return Result<BcmCrCrisesResponseTeamDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrReTeamRepositoryManager.BcmCrCrisesResponseTeamRepository.Update(item);
            try
            {
                await _bcmCrReTeamRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrCrisesResponseTeamDto>.SuccessAsync(_mapper.Map<BcmCrCrisesResponseTeamDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrCrisesResponseTeamDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
