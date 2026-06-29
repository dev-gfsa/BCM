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
    public class BcmITServiceAppDepartmentService : GenericQueryService<BcmITServiceAppDepartment, BcmITServiceAppDepartmentDto, BcmITServiceAppDepartment>, IBcmITServiceAppDepartmentService //ITServiceAppDepartment 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmITServiceAppDepartmentService(IQueryRepository<BcmITServiceAppDepartment> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmITServiceAppDepartmentAddDto>> Add(BcmITServiceAppDepartmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmITServiceAppDepartmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmITServiceAppDepartment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmITServiceAppDepartmentAddDto>(newEntity);


                return await Result<BcmITServiceAppDepartmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                if (exc?.InnerException?.Message != null)
                    return await Result<BcmITServiceAppDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.InnerException.Message}");

                return await Result<BcmITServiceAppDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmITServiceAppDepartmentEditDto>> Update(BcmITServiceAppDepartmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmITServiceAppDepartmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmITServiceAppDepartmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmITServiceAppDepartmentEditDto>.SuccessAsync(_mapper.Map<BcmITServiceAppDepartmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmITServiceAppDepartmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmITServiceAppDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmITServiceAppDepartmentDto>.SuccessAsync(_mapper.Map<BcmITServiceAppDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmITServiceAppDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmITServiceAppDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmITServiceAppDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmITServiceAppDepartmentDto>.SuccessAsync(_mapper.Map<BcmITServiceAppDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmITServiceAppDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
