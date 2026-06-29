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
    public class BcmCmpCommunicationChannelsTargetAudianceTypeService : GenericQueryService<BcmCmpCommunicationChannelsTargetAudianceType, BcmCmpCommunicationChannelsTargetAudianceTypeDto, BcmCmpCommunicationChannelsTargetAudianceTypeVw>, IBcmCmpCommunicationChannelsTargetAudianceTypeService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCommunicationChannelsTargetAudianceTypeService(IQueryRepository<BcmCmpCommunicationChannelsTargetAudianceType> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>> Add(BcmCmpCommunicationChannelsTargetAudianceTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>.FailAsync($"failed add ,{GetType()},the passed entity is NULL !!!.");
            try
            {


                var map = _mapper.Map<BcmCmpCommunicationChannelsTargetAudianceType>(entity);
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;
                map.IsDeleted = false;
                var item = await _repositoryManager.BcmCmpCommunicationChannelsTargetAudianceTypeRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (item == null) return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>.FailAsync($"failure Add ");

                var NewMap = _mapper.Map<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>(item);
                return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>.SuccessAsync(NewMap);

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeAddDto>.FailAsync($"Exception in add ,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _repositoryManager.BcmCmpCommunicationChannelsTargetAudianceTypeRepository.GetById(Id);
                if (item == null) return await Result.FailAsync($"There is no item that has this identifier ,{Id} ");
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                item.IsDeleted = true;
                _repositoryManager.BcmCmpCommunicationChannelsTargetAudianceTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpCommunicationChannelsTargetAudianceTypeDto>(item);
                return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeDto>.SuccessAsync($"succeeded Deleted {MapResult}");

            }
            catch (Exception ex)
            {
                return await Result<IResult>.FailAsync($"Exception Remove ==== {ex.Message} =====");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>> Update(BcmCmpCommunicationChannelsTargetAudianceTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCommunicationChannelsTargetAudianceTypeRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                _repositoryManager.BcmCmpCommunicationChannelsTargetAudianceTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>(item);
                return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommunicationChannelsTargetAudianceTypeEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }
        }
    }
}
