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
    public class BcmCommitteeMeetingAgendaService : GenericQueryService<BcmCommitteeMeetingAgenda, BcmCommitteeMeetingAgendaDto, BcmCommitteeMeetingAgenda>, IBcmCommitteeMeetingAgendaService //CommitteeMeetingAgenda 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCommitteeMeetingAgendaService(IQueryRepository<BcmCommitteeMeetingAgenda> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCommitteeMeetingAgendaAddDto>> Add(BcmCommitteeMeetingAgendaAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingAgendaAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCommitteeMeetingAgenda>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCommitteeMeetingAgendaAddDto>(newEntity);


                return await Result<BcmCommitteeMeetingAgendaAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCommitteeMeetingAgendaAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCommitteeMeetingAgendaEditDto>> Update(BcmCommitteeMeetingAgendaEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingAgendaEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCommitteeMeetingAgendaEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingAgendaEditDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingAgendaEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCommitteeMeetingAgendaEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingAgendaDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingAgendaDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingAgendaDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingAgendaDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingAgendaDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingAgendaRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingAgendaDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingAgendaDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingAgendaDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
