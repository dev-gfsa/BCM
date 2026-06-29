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
    public class BcmCmpDamagedAssetsDetailService : GenericQueryService<BcmCmpDamagedAssetsDetail, BcmCmpDamagedAssetsDetailDto, BcmCmpDamagedAssetsDetailVw>, IBcmCmpDamagedAssetsDetailService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpDamagedAssetsDetailService(IQueryRepository<BcmCmpDamagedAssetsDetail> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpDamagedAssetsDetailAddDto>> Add(BcmCmpDamagedAssetsDetailAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpDamagedAssetsDetailAddDto>.FailAsync($"failed{GetType} Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpDamagedAssetsDetail>(entity);
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpDamagedAssetsDetailAddDto>(item);

                return await Result<BcmCmpDamagedAssetsDetailAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpDamagedAssetsDetailAddDto>.FailAsync($"failed Add,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            if (Id <= 0) return await Result.FailAsync($"failed remove ,{Id}");

            var item = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.GetById(Id);
            if (item == null) return await Result<IResult>.FailAsync($"failed delete ,{Id}");

            item.IsDeleted = true;
            _repositoryManager.BcmCmpDamagedAssetsDetailRepository.Update(item);
            await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
            return await Result<IResult>.SuccessAsync("Success");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpDamagedAssetsDetailEditDto>> Update(BcmCmpDamagedAssetsDetailEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpDamagedAssetsDetailEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpDamagedAssetsDetailEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmCmpDamagedAssetsDetailRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamagedAssetsDetailEditDto>(item);
                return await Result<BcmCmpDamagedAssetsDetailEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpDamagedAssetsDetailEditDto>.FailAsync($"failed update,{ex}");
            }
        }
    }
}
