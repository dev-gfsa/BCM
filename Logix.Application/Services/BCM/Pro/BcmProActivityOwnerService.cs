using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Pro;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Pro;

namespace Logix.Application.Services.BCM.Pro
{
    public class BcmProActivityOwnerService : GenericQueryService<BcmProActivityOwner, BcmProActivityOwnerDto, BcmProActivityOwner>, IBcmProActivityOwnerService //ProActivityOwner 
    {
        private readonly IBCMProRepositoryManager _bCMProRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmProActivityOwnerService(IQueryRepository<BcmProActivityOwner> queryRepository, IBCMProRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMProRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmProActivityOwnerAddDto>> Add(BcmProActivityOwnerAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityOwnerAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmProActivityOwner>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMProRepositoryManager.BcmProActivityOwnerRepository.AddAndReturn(item);

                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmProActivityOwnerAddDto>(newEntity);


                return await Result<BcmProActivityOwnerAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                if (exc?.InnerException?.Message != null)
                    return await Result<BcmProActivityOwnerAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.InnerException.Message}");

                return await Result<BcmProActivityOwnerAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmProActivityOwnerEditDto>> Update(BcmProActivityOwnerEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityOwnerEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMProRepositoryManager.BcmProActivityOwnerRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmProActivityOwnerEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMProRepositoryManager.BcmProActivityOwnerRepository.Update(item);

            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityOwnerEditDto>.SuccessAsync(_mapper.Map<BcmProActivityOwnerEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmProActivityOwnerEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityOwnerRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityOwnerDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityOwnerRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityOwnerDto>.SuccessAsync(_mapper.Map<BcmProActivityOwnerDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityOwnerDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityOwnerRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityOwnerDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityOwnerRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityOwnerDto>.SuccessAsync(_mapper.Map<BcmProActivityOwnerDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityOwnerDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
