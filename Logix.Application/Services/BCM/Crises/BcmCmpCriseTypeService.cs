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
    public class BcmCmpCriseTypeService : GenericQueryService<BcmCmpCriseType, BcmCmpCriseTypeDto, BcmCmpCriseType>, IBcmCmpCriseTypeService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCriseTypeService(IQueryRepository<BcmCmpCriseType> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCriseTypeAddDto>> Add(BcmCmpCriseTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = _mapper.Map<BcmCmpCriseType>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCriseTypeRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCriseTypeAddDto>(don);

                return await Result<BcmCmpCriseTypeAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCriseTypeAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmCmpCriseTypeRepository.GetById(Id);
                if (item != null)
                {
                    item.IsDeleted = true;
                    _repositoryManager.BcmCmpCriseTypeRepository.Update(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    var result = _mapper.Map<BcmCmpCriseTypeDto>(item);
                    return await Result<BcmCmpCriseTypeDto>.SuccessAsync(result);
                }
                var items = _mapper.Map<BcmCmpCriseTypeDto>(item);
                return await Result<BcmCmpCriseTypeDto?>.FailAsync($"failed delete , message: {items}");
            }
            catch (Exception exc)
            {
                return await Result<Result>.FailAsync($"Fail Exception deleted {exc.Message} ");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCriseTypeEditDto>> Update(BcmCmpCriseTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCriseTypeRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCriseTypeEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCriseTypeRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCriseTypeEditDto>(item);
                return await Result<BcmCmpCriseTypeEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCriseTypeEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
