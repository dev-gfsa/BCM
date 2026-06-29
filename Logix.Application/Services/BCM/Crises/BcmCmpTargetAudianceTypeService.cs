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
    public class BcmCmpTargetAudianceTypeService : GenericQueryService<BcmCmpTargetAudianceType, BcmCmpTargetAudianceTypeDto, BcmCmpTargetAudianceType>, IBcmCmpTargetAudianceTypeService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpTargetAudianceTypeService(IQueryRepository<BcmCmpTargetAudianceType> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpTargetAudianceTypeAddDto>> Add(BcmCmpTargetAudianceTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpTargetAudianceTypeAddDto>.FailAsync($"failed Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpTargetAudianceType>(entity);
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmCmpTargetAudianceTypeRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpTargetAudianceTypeAddDto>(item);

                return await Result<BcmCmpTargetAudianceTypeAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpTargetAudianceTypeAddDto>.FailAsync($"failed Add,{ex}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                if (Id <= 0) return await Result.FailAsync($"failed,{Id}");

                var item = await _repositoryManager.BcmCmpTargetAudianceTypeRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"failed delete ,{Id}");

                item.IsDeleted = true;
                _repositoryManager.BcmCmpTargetAudianceTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync("Success");
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpTargetAudianceTypeDto>.FailAsync($"Exception {ex.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpTargetAudianceTypeEditDto>> Update(BcmCmpTargetAudianceTypeEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpTargetAudianceTypeEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpTargetAudianceTypeRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpTargetAudianceTypeEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmCmpTargetAudianceTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpTargetAudianceTypeEditDto>(item);
                return await Result<BcmCmpTargetAudianceTypeEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpTargetAudianceTypeEditDto>.FailAsync($"failed update,{ex}");
            }
        }
    }
}
