using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysFormService : GenericQueryService<SysForm, SysFormDto, SysFormsVw>, ISysFormService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysFormService(IQueryRepository<SysForm> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.localization = localization;
        }

        public async Task<IResult<SysFormDto>> Add(SysFormDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysFormDto>.FailAsync($"{localization.GetMessagesResource("AddNullEntity")}");

            try
            {
                entity.CreatedBy = session.UserId;
                entity.CreatedOn = DateTime.UtcNow;

                var newEntity = await _mainRepositoryManager.SysFormRepository.AddAndReturn(_mapper.Map<SysForm>(entity));

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysFormDto>(newEntity);

                return await Result<SysFormDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysFormDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysFormRepository.GetById(Id);
                if (item == null) return Result<SysFormDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysFormRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFormDto>.SuccessAsync(_mapper.Map<SysFormDto>(item), localization.GetMessagesResource("success"));
            }
            catch (Exception exp)
            {
                return await Result<SysFormDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysFormRepository.GetById(Id);
                if (item == null) return Result<SysFormDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");

                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                item.IsDeleted = true;

                _mainRepositoryManager.SysFormRepository.Update(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFormDto>.SuccessAsync(_mapper.Map<SysFormDto>(item), localization.GetMessagesResource("success"));
            }
            catch (Exception exp)
            {
                return await Result<SysFormDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<SysFormEditDto>> Update(SysFormEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysFormEditDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate"));

            try
            {
                var item = await _mainRepositoryManager.SysFormRepository.GetById(entity.Id ?? 0);

                if (item == null) return await Result<SysFormEditDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate"));

                entity.ModifiedBy = session.UserId;
                entity.ModifiedOn = DateTime.UtcNow;

                _mapper.Map(entity, item);

                _mainRepositoryManager.SysFormRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFormEditDto>.SuccessAsync(_mapper.Map<SysFormEditDto>(item), localization.GetMessagesResource("success"));
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<SysFormEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
