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
    public class BcmCmpExternalVendorCommuncationService : GenericQueryService<BcmCmpExternalVendorCommuncation, BcmCmpExternalVendorCommuncationDto, BcmCmpExternalVendorCommuncationVw>, IBcmCmpExternalVendorCommuncationService //CmpExternalVendorCommuncation
    {
        private readonly IBCMCrisesRepositoryManager _criserepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpExternalVendorCommuncationService(IQueryRepository<BcmCmpExternalVendorCommuncation> queryRepository, IBCMCrisesRepositoryManager crisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._criserepositoryManager = crisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpExternalVendorCommuncationAddDto>> Add(BcmCmpExternalVendorCommuncationAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpExternalVendorCommuncationAddDto>.FailAsync($"failes add ,{GetType()},the passed entity is NULL !!!.");
            try
            {
                var map = _mapper.Map<BcmCmpExternalVendorCommuncation>(entity);
                map.IsDeleted = false;
                var item = await _criserepositoryManager.BcmCmpExternalVendorCommuncationRepository.AddAndReturn(map);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (item == null) return await Result<BcmCmpExternalVendorCommuncationAddDto>.FailAsync($"failure Add ");

                var NewMap = _mapper.Map<BcmCmpExternalVendorCommuncationAddDto>(item);
                return await Result<BcmCmpExternalVendorCommuncationAddDto>.SuccessAsync(NewMap);

            }
            catch (Exception ex)
            {
                return await Result<BcmCmpExternalVendorCommuncationAddDto>.FailAsync($"Exception in add ,{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            if (Id <= 0) return await Result<IResult>.FailAsync($"not pass ID,{Id}");

            try
            {
                var item = await _criserepositoryManager.BcmCmpExternalVendorCommuncationRepository.GetById(Id);
                if (item == null) return await Result<IResult>.FailAsync($"There is no item that has this identifier ,{Id} ");

                item.IsDeleted = true;
                _criserepositoryManager.BcmCmpExternalVendorCommuncationRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var MapResult = _mapper.Map<BcmCmpExternalVendorCommuncationDto>(item);
                return await Result<BcmCmpExternalVendorCommuncationDto>.SuccessAsync($"succeeded Deleted {MapResult}");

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

        public async Task<IResult<BcmCmpExternalVendorCommuncationEditDto>> Update(BcmCmpExternalVendorCommuncationEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpExternalVendorCommuncationEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");



            try
            {
                var id = entity.Id;
                var item = await _criserepositoryManager.BcmCmpExternalVendorCommuncationRepository.GetById(id);
                if (item == null) return await Result<BcmCmpExternalVendorCommuncationEditDto>.FailAsync($"identifier Edi{item}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                _criserepositoryManager.BcmCmpExternalVendorCommuncationRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var NewMap = _mapper.Map<BcmCmpExternalVendorCommuncationEditDto>(item);
                return await Result<BcmCmpExternalVendorCommuncationEditDto>.SuccessAsync(NewMap);



            }
            catch (Exception ex)
            {
                return await Result<BcmCmpExternalVendorCommuncationEditDto>.FailAsync($"Exception Edi ==== {ex.Message} =====");
            }

        }
    }
}
