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
    public class BcmProActivityPersonsInvolveService : GenericQueryService<BcmProActivityPersonsInvolve, BcmProActivityPersonsInvolveDto, BcmProActivityPersonsInvolve>, IBcmProActivityPersonsInvolveService //ProActivityPersonsInvolve 
    {
        private readonly IBCMProRepositoryManager _bCMProRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmProActivityPersonsInvolveService(IQueryRepository<BcmProActivityPersonsInvolve> queryRepository, IBCMProRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMProRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmProActivityPersonsInvolveAddDto>> Add(BcmProActivityPersonsInvolveAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityPersonsInvolveAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmProActivityPersonsInvolve>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.AddAndReturn(item);

                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmProActivityPersonsInvolveAddDto>(newEntity);


                return await Result<BcmProActivityPersonsInvolveAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                if (exc?.InnerException?.Message != null)
                    return await Result<BcmProActivityPersonsInvolveAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.InnerException.Message}");

                return await Result<BcmProActivityPersonsInvolveAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmProActivityPersonsInvolveEditDto>> Update(BcmProActivityPersonsInvolveEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmProActivityPersonsInvolveEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmProActivityPersonsInvolveEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.Update(item);

            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityPersonsInvolveEditDto>.SuccessAsync(_mapper.Map<BcmProActivityPersonsInvolveEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmProActivityPersonsInvolveEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityPersonsInvolveDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityPersonsInvolveDto>.SuccessAsync(_mapper.Map<BcmProActivityPersonsInvolveDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityPersonsInvolveDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.GetById(Id);
            if (item == null) return Result<BcmProActivityPersonsInvolveDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMProRepositoryManager.BcmProActivityPersonsInvolveRepository.Update(item);
            try
            {
                await _bCMProRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmProActivityPersonsInvolveDto>.SuccessAsync(_mapper.Map<BcmProActivityPersonsInvolveDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmProActivityPersonsInvolveDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
