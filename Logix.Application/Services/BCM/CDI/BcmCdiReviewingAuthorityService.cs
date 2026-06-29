using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CDI;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Services.BCM.CDI
{


    public class BcmCdiReviewingAuthorityService : GenericQueryService<BcmCdiReviewingAuthority, BcmCdiReviewingAuthorityDto, BcmCdiReviewingAuthorityVw>, IBcmCdiReviewingAuthorityService //BcmCdiReviewingAuthority 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCdiReviewingAuthorityService(IQueryRepository<BcmCdiReviewingAuthority> queryRepository, IBCMCDIRepositoryManager cdiRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCdiRepositoryManager = cdiRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiReviewingAuthorityAddDto>> Add(BcmCdiReviewingAuthorityAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiReviewingAuthorityAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCdiReviewingAuthority>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.AddAndReturn(item);

                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCdiReviewingAuthorityAddDto>(newEntity);


                return await Result<BcmCdiReviewingAuthorityAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCdiReviewingAuthorityAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiReviewingAuthorityEditDto>> Update(BcmCdiReviewingAuthorityEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiReviewingAuthorityEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiReviewingAuthorityEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiReviewingAuthorityEditDto>.SuccessAsync(_mapper.Map<BcmCdiReviewingAuthorityEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiReviewingAuthorityEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.GetById(Id);
            if (item == null) return Result<BcmCdiReviewingAuthorityDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiReviewingAuthorityDto>.SuccessAsync(_mapper.Map<BcmCdiReviewingAuthorityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiReviewingAuthorityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.GetById(Id);
            if (item == null) return Result<BcmCdiReviewingAuthorityDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiReviewingAuthorityRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiReviewingAuthorityDto>.SuccessAsync(_mapper.Map<BcmCdiReviewingAuthorityDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiReviewingAuthorityDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
