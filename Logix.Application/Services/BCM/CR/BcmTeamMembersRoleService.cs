using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR

{

    public class BcmTeamMembersRoleService : GenericQueryService<BcmTeamMembersRole, BcmTeamMembersRoleDto, BcmTeamMembersRole>, IBcmTeamMembersRoleService //BcmTeamMembersRole 
    {
        private readonly IBCMCRRepositoryManager _bcmTeamMemRolRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmTeamMembersRoleService(IQueryRepository<BcmTeamMembersRole> queryRepository, IBCMCRRepositoryManager teamMemRolRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmTeamMemRolRepositoryManager = teamMemRolRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmTeamMembersRoleAddDto>> Add(BcmTeamMembersRoleAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamMembersRoleAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmTeamMembersRole>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.ModifiedOn = DateTime.UtcNow;

                var newEntity = await _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.AddAndReturn(item);

                await _bcmTeamMemRolRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmTeamMembersRoleAddDto>(newEntity);


                return await Result<BcmTeamMembersRoleAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmTeamMembersRoleAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmTeamMembersRoleEditDto>> Update(BcmTeamMembersRoleEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamMembersRoleEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmTeamMembersRoleEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.Update(item);

            try
            {
                await _bcmTeamMemRolRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMembersRoleEditDto>.SuccessAsync(_mapper.Map<BcmTeamMembersRoleEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmTeamMembersRoleEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.GetById(Id);
            if (item == null) return Result<BcmTeamMembersRoleDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.Update(item);
            try
            {
                await _bcmTeamMemRolRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMembersRoleDto>.SuccessAsync(_mapper.Map<BcmTeamMembersRoleDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamMembersRoleDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.GetById(Id);
            if (item == null) return Result<BcmTeamMembersRoleDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamMemRolRepositoryManager.BcmTeamMembersRoleRepository.Update(item);
            try
            {
                await _bcmTeamMemRolRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMembersRoleDto>.SuccessAsync(_mapper.Map<BcmTeamMembersRoleDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamMembersRoleDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

