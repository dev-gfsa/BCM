using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Services.BCM.Framework
{
    public class BcmDocumentAuthorService : GenericQueryService<BcmDocumentAuthor, BcmDocumentAuthorDto, BcmDocumentAuthor>, IBcmDocumentAuthorService //DocumentAuthor 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmDocumentAuthorService(IQueryRepository<BcmDocumentAuthor> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmDocumentAuthorAddDto>> Add(BcmDocumentAuthorAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDocumentAuthorAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmDocumentAuthor>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmDocumentAuthorAddDto>(newEntity);


                return await Result<BcmDocumentAuthorAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmDocumentAuthorAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmDocumentAuthorEditDto>> Update(BcmDocumentAuthorEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDocumentAuthorEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmDocumentAuthorEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentAuthorEditDto>.SuccessAsync(_mapper.Map<BcmDocumentAuthorEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmDocumentAuthorEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.GetById(Id);
            if (item == null) return Result<BcmDocumentAuthorDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentAuthorDto>.SuccessAsync(_mapper.Map<BcmDocumentAuthorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDocumentAuthorDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.GetById(Id);
            if (item == null) return Result<BcmDocumentAuthorDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDocumentAuthorRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentAuthorDto>.SuccessAsync(_mapper.Map<BcmDocumentAuthorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDocumentAuthorDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
