using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpPlanTeamService : GenericQueryService<BcmCmpPlanTeam, BcmCmpPlanTeamDto, BcmCmpPlanTeamVw>, IBcmCmpPlanTeamService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpPlanTeamService(IQueryRepository<BcmCmpPlanTeam> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpPlanTeamAddDto>> Add(BcmCmpPlanTeamAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpPlanTeamAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpPlanTeam>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpPlanTeamRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpPlanTeamAddDto>(don);

                return await Result<BcmCmpPlanTeamAddDto>.SuccessAsync(result, "item added successfully");


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpPlanTeamAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpPlanTeamRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpPlanTeamRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpPlanTeamDto>(item);
                return await Result<BcmCmpPlanTeamDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpPlanTeamDto>(item);
            return await Result<BcmCmpPlanTeamDto?>.FailAsync($"failded delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpPlanTeamEditDto>> Update(BcmCmpPlanTeamEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpPlanTeamEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpPlanTeamRepository.GetById(id);
                if (item == null) return await Result<BcmCmpPlanTeamEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpPlanTeamRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpPlanTeamEditDto>(item);
                return await Result<BcmCmpPlanTeamEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpPlanTeamEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
