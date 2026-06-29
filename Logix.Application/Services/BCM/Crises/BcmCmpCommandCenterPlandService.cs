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
    public class BcmCmpCommandCenterPlandService : GenericQueryService<BcmCmpCommandCenterPland, BcmCmpCommandCenterPlandDto, BcmCmpCommandCenterPlandVw>, IBcmCmpCommandCenterPlandService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCommandCenterPlandService(IQueryRepository<BcmCmpCommandCenterPland> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCommandCenterPlandAddDto>> Add(BcmCmpCommandCenterPlandAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommandCenterPlandAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpCommandCenterPland>(entity);
                item.IsDeleted = false;
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                var result = await _repositoryManager.BcmCmpCommandCenterPlandRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpCommandCenterPlandAddDto>(item);

                return await Result<BcmCmpCommandCenterPlandAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommandCenterPlandAddDto>.FailAsync($"faild Add,{ex}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpCommandCenterPlandRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpCommandCenterPlandRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommandCenterPlandDto>(item);
                return await Result<BcmCmpCommandCenterPlandDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpCommandCenterPlandDto>(item);
            return await Result<BcmCmpCommandCenterPlandDto?>.FailAsync($"faild delet CommetCenterPland , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCommandCenterPlandEditDto>> Update(BcmCmpCommandCenterPlandEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommandCenterPlandEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCommandCenterPlandRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCommandCenterPlandEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCommandCenterPlandRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommandCenterPlandEditDto>(item);
                return await Result<BcmCmpCommandCenterPlandEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommandCenterPlandEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
