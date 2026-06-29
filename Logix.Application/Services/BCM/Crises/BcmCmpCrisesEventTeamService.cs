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
    public class BcmCmpCrisesEventTeamService : GenericQueryService<BcmCmpCrisesEventTeam, BcmCmpCrisesEventTeamDto, BcmCmpCrisesEventTeamVw>, IBcmCmpCrisesEventTeamService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCrisesEventTeamService(IQueryRepository<BcmCmpCrisesEventTeam> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCrisesEventTeamAddDto>> Add(BcmCmpCrisesEventTeamAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisesEventTeamAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpCrisesEventTeam>(entity);
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCrisesEventTeamRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCrisesEventTeamAddDto>(don);

                return await Result<BcmCmpCrisesEventTeamAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCrisesEventTeamAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmCmpCrisesEventTeamRepository.GetById(Id);
                if (item != null)
                {
                    item.IsDeleted = true;
                    _repositoryManager.BcmCmpCrisesEventTeamRepository.Update(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    var result = _mapper.Map<BcmCmpCrisesEventTeamDto>(item);
                    return await Result<BcmCmpCrisesEventTeamDto>.SuccessAsync(result);
                }
                var items = _mapper.Map<BcmCmpCrisesEventTeamDto>(item);
                return await Result<Result>.FailAsync($"Fail  DELETED");
            }
            catch (Exception exc)
            {
                return await Result<Result<object>>.FailAsync($"Fail Exception {exc.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCrisesEventTeamEditDto>> Update(BcmCmpCrisesEventTeamEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpCrisesEventTeamEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCrisesEventTeamRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCrisesEventTeamEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCrisesEventTeamRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCrisesEventTeamEditDto>(item);
                return await Result<BcmCmpCrisesEventTeamEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCrisesEventTeamEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
