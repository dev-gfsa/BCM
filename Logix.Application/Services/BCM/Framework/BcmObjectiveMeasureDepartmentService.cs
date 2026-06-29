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
    public class BcmObjectiveMeasureDepartmentService : GenericQueryService<BcmObjectiveMeasureDepartment, BcmObjectiveMeasureDepartmentDto, BcmObjectiveMeasureDepartment>, IBcmObjectiveMeasureDepartmentService //ObjectiveMeasureDepartment 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmObjectiveMeasureDepartmentService(IQueryRepository<BcmObjectiveMeasureDepartment> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmObjectiveMeasureDepartmentAddDto>> Add(BcmObjectiveMeasureDepartmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmObjectiveMeasureDepartmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmObjectiveMeasureDepartment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmObjectiveMeasureDepartmentAddDto>(newEntity);


                return await Result<BcmObjectiveMeasureDepartmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                if (exc?.InnerException?.Message != null)
                    return await Result<BcmObjectiveMeasureDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.InnerException.Message}");

                return await Result<BcmObjectiveMeasureDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmObjectiveMeasureDepartmentEditDto>> Update(BcmObjectiveMeasureDepartmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmObjectiveMeasureDepartmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmObjectiveMeasureDepartmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmObjectiveMeasureDepartmentEditDto>.SuccessAsync(_mapper.Map<BcmObjectiveMeasureDepartmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmObjectiveMeasureDepartmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmObjectiveMeasureDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmObjectiveMeasureDepartmentDto>.SuccessAsync(_mapper.Map<BcmObjectiveMeasureDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmObjectiveMeasureDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmObjectiveMeasureDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmObjectiveMeasureDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmObjectiveMeasureDepartmentDto>.SuccessAsync(_mapper.Map<BcmObjectiveMeasureDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmObjectiveMeasureDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
