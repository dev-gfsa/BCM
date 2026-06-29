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
    public class BcmCmpDamageAssetAssessmentService : GenericQueryService<BcmCmpDamageAssetAssessment, BcmCmpDamageAssetAssessmentDto, BcmCmpDamageAssetAssessmentVw>, IBcmCmpDamageAssetAssessmentService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpDamageAssetAssessmentService(IQueryRepository<BcmCmpDamageAssetAssessment> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpDamageAssetAssessmentAddDto>> Add(BcmCmpDamageAssetAssessmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpDamageAssetAssessmentAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpDamageAssetAssessment>(entity);
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpDamageAssetAssessmentRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamageAssetAssessmentAddDto>(don);

                return await Result<BcmCmpDamageAssetAssessmentAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpDamageAssetAssessmentAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<BcmCmpDamageAssetAssessmentDto>> AddAddDamageAssetAssessmen(BcmCmpDamageAssetAssessmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpDamageAssetAssessmentDto>.FailAsync($"faild Add,{entity}");

            try
            {
                await _repositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
                 var item = _mapper.Map<BcmCmpDamageAssetAssessment>(entity);
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpDamageAssetAssessmentRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamageAssetAssessmentDto>(don);

               
                    foreach (var subitem in entity.Details)
                    {
                      var MapAdd = _mapper.Map<BcmCmpDamagedAssetsDetail>(subitem);
                        MapAdd.CreatedOn = DateTime.UtcNow;
                        MapAdd.CreatedBy = session.UserId;
                        MapAdd.IsDeleted = false;
                        MapAdd.DamageAssetId=don.Id;

                        var subAdd = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.AddAndReturn(MapAdd);
                       await  _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    }

                await _repositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<BcmCmpDamageAssetAssessmentDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpDamageAssetAssessmentDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            var item = await _repositoryManager.BcmCmpDamageAssetAssessmentRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpDamageAssetAssessmentRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamageAssetAssessmentDto>(item);
                return await Result<BcmCmpDamageAssetAssessmentDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpDamageAssetAssessmentDto>(item);
            return await Result<BcmCmpDamageAssetAssessmentDto?>.FailAsync($"faild delet , massge: {items}");
        }


        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpDamageAssetAssessmentEditDto>> Update(BcmCmpDamageAssetAssessmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync("fail update");

            try
            {
               
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpDamageAssetAssessmentRepository.GetById(id);
                if (item == null) return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpDamageAssetAssessmentRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamageAssetAssessmentEditDto>(item);


               
                return await Result<BcmCmpDamageAssetAssessmentEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult<BcmCmpDamageAssetAssessmentEditDto>> UpdateDamagAssessmen(BcmCmpDamageAssetAssessmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync("fail update");

            try
            {
                await _repositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
                var item = await _repositoryManager.BcmCmpDamageAssetAssessmentRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpDamageAssetAssessmentRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpDamageAssetAssessmentEditDto>(item);

                foreach (var subitem in entity.Details)
                {
                    var edite = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.GetOne(z => z.Id == subitem.Id && z.DamageAssetId == item.Id);

                    if (edite == null && subitem.Id == 0)
                    {
                        var MapAdd = _mapper.Map<BcmCmpDamagedAssetsDetail>(subitem);
                        MapAdd.CreatedOn = DateTime.UtcNow;
                        MapAdd.CreatedBy = session.UserId;
                        MapAdd.IsDeleted = false;
                        MapAdd.DamageAssetId = item.Id;

                        var subAdd = await _repositoryManager.BcmCmpDamagedAssetsDetailRepository.AddAndReturn(MapAdd);
                        await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    }
                    else
                    {
                        _mapper.Map(subitem, edite);
                        edite.ModifiedOn = DateTime.UtcNow;
                        edite.ModifiedBy = session.UserId;
                        edite.IsDeleted = false;
                        edite.DamageAssetId = item.Id;

                        _repositoryManager.BcmCmpDamagedAssetsDetailRepository.Update(edite);
                        await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    }



                }
                await _repositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);



                return await Result<BcmCmpDamageAssetAssessmentEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpDamageAssetAssessmentEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
