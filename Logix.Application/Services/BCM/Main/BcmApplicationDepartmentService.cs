using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmApplicationDepartmentService : GenericQueryService<BcmApplicationDepartment, BcmApplicationDepartmentDto, BcmApplicationDepartment>, IBcmApplicationDepartmentService //Application 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmApplicationDepartmentService(IQueryRepository<BcmApplicationDepartment> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmApplicationDepartmentAddDto>> Add(BcmApplicationDepartmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmApplicationDepartmentAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmApplicationDepartment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.AddAndReturn(item);

                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmApplicationDepartmentAddDto>(newEntity);


                return await Result<BcmApplicationDepartmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmApplicationDepartmentAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmApplicationDepartmentEditDto>> Update(BcmApplicationDepartmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmApplicationDepartmentEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmApplicationDepartmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationDepartmentEditDto>.SuccessAsync(_mapper.Map<BcmApplicationDepartmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmApplicationDepartmentEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmApplicationDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationDepartmentDto>.SuccessAsync(_mapper.Map<BcmApplicationDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmApplicationDepartmentDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmApplicationDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmApplicationDepartmentRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationDepartmentDto>.SuccessAsync(_mapper.Map<BcmApplicationDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmApplicationDepartmentDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
