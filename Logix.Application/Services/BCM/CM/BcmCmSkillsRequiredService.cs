using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Application.Wrapper;

namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmSkillsRequiredService : GenericQueryService<BcmCmSkillsRequired, BcmCmSkillsRequiredDto, BcmCmSkillsRequiredVw>, IBcmCmSkillsRequiredService

    {
        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmSkillsRequiredService(IQueryRepository<BcmCmSkillsRequired> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmSkillsRequiredAddDto>> Add(BcmCmSkillsRequiredAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmSkillsRequiredAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmSkillsRequired>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmSkillsRequiredRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmSkillsRequiredAddDto>(newEntity);


                return await Result<BcmCmSkillsRequiredAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmSkillsRequiredAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmSkillsRequiredRepository.GetById(Id);
            if (item == null) return Result<BcmCmRequiredActionPlanDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmSkillsRequiredRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmSkillsRequiredDto>.SuccessAsync(_mapper.Map<BcmCmSkillsRequiredDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmSkillsRequiredDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmSkillsRequiredEditDto>> Update(BcmCmSkillsRequiredEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmSkillsRequiredEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmSkillsRequiredRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmSkillsRequiredEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;


            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmSkillsRequiredRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmSkillsRequiredEditDto>.SuccessAsync(_mapper.Map<BcmCmSkillsRequiredEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmSkillsRequiredEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
