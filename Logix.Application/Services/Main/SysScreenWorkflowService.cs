using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysScreenWorkflowService : GenericQueryService<SysScreenWorkflow, SysScreenWorkflowDto, SysScreenWorkflow>, ISysScreenWorkflowService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public SysScreenWorkflowService(IQueryRepository<SysScreenWorkflow> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper,
            ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.localization = localization;
        }

        public async Task<IResult<SysScreenWorkflowDto>> Add(SysScreenWorkflowDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysScreenWorkflowDto>.FailAsync($"{localization.GetResource1("AddNullEntity")}");

            try
            {
                entity.CreatedBy = session.UserId;
                entity.CreatedOn = DateTime.Now;
                var item = _mapper.Map<SysScreenWorkflow>(entity);
                var newEntity = await _mainRepositoryManager.SysScreenWorkflowRepository.AddAndReturn(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysScreenWorkflowDto>(newEntity);

                return await Result<SysScreenWorkflowDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysScreenWorkflowDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<SysScreenWorkflowDto>> Update(SysScreenWorkflowDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysScreenWorkflowDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _mainRepositoryManager.SysScreenWorkflowRepository.GetById(entity.Id);

            if (item == null) return await Result<SysScreenWorkflowDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedBy = session.UserId;
            item.ModifiedOn = DateTime.UtcNow;

            _mapper.Map(entity, item);

            _mainRepositoryManager.SysScreenWorkflowRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysScreenWorkflowDto>.SuccessAsync(_mapper.Map<SysScreenWorkflowDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<SysScreenWorkflowDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysScreenWorkflowRepository.GetById(Id);
            if (item == null) return Result<SysScreenWorkflowDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mainRepositoryManager.SysScreenWorkflowRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysScreenWorkflowDto>.SuccessAsync(_mapper.Map<SysScreenWorkflowDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysScreenWorkflowDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysScreenWorkflowRepository.GetById(Id);
            if (item == null) return Result<SysScreenWorkflowDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mainRepositoryManager.SysScreenWorkflowRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysScreenWorkflowDto>.SuccessAsync(_mapper.Map<SysScreenWorkflowDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysScreenWorkflowDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public Task<IResult<IEnumerable<SysScreenWorkflow>>> GetAllVW(Expression<Func<SysScreenWorkflow, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysScreenWorkflow>> GetOneVW(Expression<Func<SysScreenWorkflow, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
