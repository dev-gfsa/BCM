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
    public class BcmCmpSetupCommandCenterService : GenericQueryService<BcmCmpSetupCommandCenter, BcmCmpSetupCommandCenterDto, BcmCmpSetupCommandCenterVw>, IBcmCmpSetupCommandCenterService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpSetupCommandCenterService(IQueryRepository<BcmCmpSetupCommandCenter> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpSetupCommandCenterAddDto>> Add(BcmCmpSetupCommandCenterAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpSetupCommandCenterAddDto>.FailAsync($"failes add ,{GetType()},the passed entity is NULL !!!.");
            try
            {
                var map = _mapper.Map<BcmCmpSetupCommandCenter>(entity);
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;
                map.IsDeleted = false;
                var item = await _repositoryManager.BcmCmpSetupCommandCenterRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (item == null) return await Result<BcmCmpSetupCommandCenterAddDto>.FailAsync($"failure Add ");

                var NewMap = _mapper.Map<BcmCmpSetupCommandCenterAddDto>(item);
                return await Result<BcmCmpSetupCommandCenterAddDto>.SuccessAsync(NewMap);

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpSetupCommandCenterAddDto>.FailAsync($"Exception in add ,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result<IResult>.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _repositoryManager.BcmCmpSetupCommandCenterRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"There is no item that has this identifier ,{Id} ");

                item.IsDeleted = true;
                _repositoryManager.BcmCmpSetupCommandCenterRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpSetupCommandCenterDto>(item);
                return await Result<BcmCmpSetupCommandCenterDto>.SuccessAsync($"succeeded Deleted {MapResult}");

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

        public async Task<IResult<BcmCmpSetupCommandCenterEditDto>> Update(BcmCmpSetupCommandCenterEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpSetupCommandCenterEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpSetupCommandCenterRepository.GetById(id);
                if (item == null) return await Result<BcmCmpSetupCommandCenterEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                _repositoryManager.BcmCmpSetupCommandCenterRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpSetupCommandCenterEditDto>(item);
                return await Result<BcmCmpSetupCommandCenterEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpSetupCommandCenterEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }

        }
    }
}
