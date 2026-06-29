using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BCP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Services.BCM.BCP
{
    public class BcmBcpEmergencyContactService : GenericQueryService<BcmBcpEmergencyContact, BcmBcpEmergencyContactDto, BcmBcpEmergencyContact>, IBcmBcpEmergencyContactService //BcmBcpEmergencyContact 
    {
        private readonly IBCMBCPRepositoryManager _bCMBCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBcpEmergencyContactService(IQueryRepository<BcmBcpEmergencyContact> queryRepository, IBCMBCPRepositoryManager BCPRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBCPRepositoryManager = BCPRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBcpEmergencyContactDto>> Add(BcmBcpEmergencyContactDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpEmergencyContactDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBcpEmergencyContact>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.AddAndReturn(item);

                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcpEmergencyContactDto>(newEntity);


                return await Result<BcmBcpEmergencyContactDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBcpEmergencyContactDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBcpEmergencyContactEditDto>> Update(BcmBcpEmergencyContactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpEmergencyContactEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBcpEmergencyContactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.Update(item);

            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpEmergencyContactEditDto>.SuccessAsync(_mapper.Map<BcmBcpEmergencyContactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcpEmergencyContactEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.GetById(Id);
            if (item == null) return Result<BcmBcpEmergencyContactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpEmergencyContactDto>.SuccessAsync(_mapper.Map<BcmBcpEmergencyContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpEmergencyContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.GetById(Id);
            if (item == null) return Result<BcmBcpEmergencyContactDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpEmergencyContactRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpEmergencyContactDto>.SuccessAsync(_mapper.Map<BcmBcpEmergencyContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpEmergencyContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
