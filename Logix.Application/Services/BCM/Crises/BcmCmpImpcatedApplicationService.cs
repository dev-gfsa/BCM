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
    public class BcmCmpImpcatedApplicationService : GenericQueryService<BcmCmpImpcatedApplication, BcmCmpImpcatedApplicationDto, BcmCmpImpcatedApplicationsVw>, IBcmCmpImpcatedApplicationService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpImpcatedApplicationService(IQueryRepository<BcmCmpImpcatedApplication> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpImpcatedApplicationAddDto>> Add(BcmCmpImpcatedApplicationAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpImpcatedApplicationAddDto>.FailAsync($"failed{GetType} Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpImpcatedApplication>(entity);
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmCmpImpcatedApplicationRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpImpcatedApplicationAddDto>(item);

                return await Result<BcmCmpImpcatedApplicationAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedApplicationAddDto>.FailAsync($"failed Add,{ex}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result.FailAsync($"failed,{Id}");

            var item = await _repositoryManager.BcmCmpImpcatedApplicationRepository.GetById(Id);
            if (item == null) return await Result<IResult>.FailAsync($"failed delete ,{Id}");

            item.IsDeleted = true;
            _repositoryManager.BcmCmpImpcatedApplicationRepository.Update(item);
            await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
            return await Result<IResult>.SuccessAsync("Success");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpImpcatedApplicationEditDto>> Update(BcmCmpImpcatedApplicationEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpImpcatedApplicationEditDto>.FailAsync($"failed, {entity}");
            try
            {
                var item = await _repositoryManager.BcmCmpImpcatedApplicationRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpImpcatedApplicationEditDto>.FailAsync($" failed update,{entity}");
                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmCmpImpcatedApplicationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpImpcatedApplicationEditDto>(item);
                return await Result<BcmCmpImpcatedApplicationEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpImpcatedApplicationEditDto>.FailAsync($"failed update,{ex}");
            }
        }
    }
}
