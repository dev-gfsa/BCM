using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpAssetTypeService : GenericQueryService<BcmCmpAssetType, BcmCmpAssetTypeDto, BcmCmpAssetType>, IBcmCmpAssetTypeService
    {

        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpAssetTypeService(IQueryRepository<BcmCmpAssetType> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCmpAssetTypeAddDto>> Add(BcmCmpAssetTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpAssetTypeAddDto>.FailAsync($"no find data ,{GetType}");

            try
            {
                var item = _mapper.Map<BcmCmpAssetType>(entity);
                item.CreatedBy = DateTime.Now;
                item.CreatedOn = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpAssetTypeRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpAssetTypeAddDto>(don);

                return await Result<BcmCmpAssetTypeAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpAssetTypeAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpAssetTypeRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpAssetTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpAssetTypeDto>(item);
                return await Result<BcmCmpAssetTypeDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpAssetTypeDto>(item);
            return await Result<BcmCmpAssetTypeDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpAssetTypeEditDto>> Update(BcmCmpAssetTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpAssetTypeEditDto>.FailAsync($" failed update,{entity}");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpAssetTypeRepository.GetById(id);
                if (item == null) return await Result<BcmCmpAssetTypeEditDto>.FailAsync($" failed update,{id}");

                _mapper.Map(entity, item);
                item.ModifiedBy = DateTime.Now;
                item.ModifiedOn = session.UserId;

                _repositoryManager.BcmCmpAssetTypeRepository.Update(item);

                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var resit = _mapper.Map<BcmCmpAssetTypeEditDto>(item);
                return await Result<BcmCmpAssetTypeEditDto>.SuccessAsync(resit);

            }
            catch (Exception exc)
            {
                return await Result<BcmCmpAssetTypeEditDto>.FailAsync($"Exception Edit,{exc.Message} ");
            }
        }
    }
}

