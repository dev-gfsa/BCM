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
    public class BcmFunctionDepartmentService : GenericQueryService<BcmFunctionDepartment, BcmFunctionDepartmentDto, BcmFunctionDepartment>, IBcmFunctionDepartmentService //FunctionDepartment 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmFunctionDepartmentService(IQueryRepository<BcmFunctionDepartment> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmFunctionDepartmentAddDto>> Add(BcmFunctionDepartmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFunctionDepartmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmFunctionDepartment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmFunctionDepartmentAddDto>(newEntity);


                return await Result<BcmFunctionDepartmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                if (exc?.InnerException?.Message != null)
                    return await Result<BcmFunctionDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.InnerException.Message}");

                return await Result<BcmFunctionDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmFunctionDepartmentEditDto>> Update(BcmFunctionDepartmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFunctionDepartmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmFunctionDepartmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFunctionDepartmentEditDto>.SuccessAsync(_mapper.Map<BcmFunctionDepartmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmFunctionDepartmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmFunctionDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFunctionDepartmentDto>.SuccessAsync(_mapper.Map<BcmFunctionDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFunctionDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmFunctionDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmFunctionDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFunctionDepartmentDto>.SuccessAsync(_mapper.Map<BcmFunctionDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFunctionDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
