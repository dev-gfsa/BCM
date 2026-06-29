using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Services.BCM.BIA
{
    public class BcmBiaLocationDependencyService : GenericQueryService<BcmBiaLocationDependency, BcmBiaLocationDependencyDto, BcmBiaLocationDependency>, IBcmBiaLocationDependencyService //BiaLocationDependency 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaLocationDependencyService(IQueryRepository<BcmBiaLocationDependency> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaLocationDependencyAddDto>> Add(BcmBiaLocationDependencyAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaLocationDependencyAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaLocationDependency>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaLocationDependencyAddDto>(newEntity);


                return await Result<BcmBiaLocationDependencyAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaLocationDependencyAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaLocationDependencyEditDto>> Update(BcmBiaLocationDependencyEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaLocationDependencyEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaLocationDependencyEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaLocationDependencyEditDto>.SuccessAsync(_mapper.Map<BcmBiaLocationDependencyEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaLocationDependencyEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.GetById(Id);
            if (item == null) return Result<BcmBiaLocationDependencyDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaLocationDependencyDto>.SuccessAsync(_mapper.Map<BcmBiaLocationDependencyDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaLocationDependencyDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.GetById(Id);
            if (item == null) return Result<BcmBiaLocationDependencyDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaLocationDependencyRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaLocationDependencyDto>.SuccessAsync(_mapper.Map<BcmBiaLocationDependencyDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaLocationDependencyDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
