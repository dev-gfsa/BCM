using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{

    public class BcmCrEmergencyContactService : GenericQueryService<BcmCrEmergencyContact, BcmCrEmergencyContactDto, BcmCrEmergencyContactVw>, IBcmCrEmergencyContactService //BcmCrEmergencyContact 
    {
        private readonly IBCMCRRepositoryManager _bcmEmgContRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrEmergencyContactService(IQueryRepository<BcmCrEmergencyContact> queryRepository, IBCMCRRepositoryManager crEmgContRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmEmgContRepositoryManager = crEmgContRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrEmergencyContactAddDto>> Add(BcmCrEmergencyContactAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrEmergencyContactAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrEmergencyContact>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.AddAndReturn(item);

                await _bcmEmgContRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrEmergencyContactAddDto>(newEntity);


                return await Result<BcmCrEmergencyContactAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrEmergencyContactAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrEmergencyContactEditDto>> Update(BcmCrEmergencyContactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrEmergencyContactEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrEmergencyContactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.Update(item);

            try
            {
                await _bcmEmgContRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrEmergencyContactEditDto>.SuccessAsync(_mapper.Map<BcmCrEmergencyContactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrEmergencyContactEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.GetById(Id);
            if (item == null) return Result<BcmCrEmergencyContactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.Update(item);
            try
            {
                await _bcmEmgContRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrEmergencyContactDto>.SuccessAsync(_mapper.Map<BcmCrEmergencyContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrEmergencyContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.GetById(Id);
            if (item == null) return Result<BcmCrEmergencyContactDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmEmgContRepositoryManager.BcmCrEmergencyContactRepository.Update(item);
            try
            {
                await _bcmEmgContRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrEmergencyContactDto>.SuccessAsync(_mapper.Map<BcmCrEmergencyContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrEmergencyContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
