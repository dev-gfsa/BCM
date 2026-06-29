using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfDynamicAttributeService : GenericQueryService<WfDynamicAttribute, WfDynamicAttributeDto, WfDynamicAttributesVw>, IWfDynamicAttributeService
    {
        private readonly IWFRepositoryManager wFRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public WfDynamicAttributeService(IQueryRepository<WfDynamicAttribute> queryRepository, IWFRepositoryManager wFRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this.wFRepositoryManager = wFRepositoryManager;
            this._mapper = mapper;

            this.session = session;
        }

        public async Task<IResult<WfDynamicAttributeDto>> Add(WfDynamicAttributeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WfDynamicAttributeDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WfDynamicAttribute>(entity);
                var newEntity = await wFRepositoryManager.WfDynamicAttributeRepository.AddAndReturn(item);

                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WfDynamicAttributeDto>(newEntity);


                return await Result<WfDynamicAttributeDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WfDynamicAttributeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await wFRepositoryManager.WfDynamicAttributeRepository.GetById(Id);
            if (item == null) return Result<WfDynamicAttributeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            wFRepositoryManager.WfDynamicAttributeRepository.Update(item);
            try
            {
                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WfDynamicAttributeDto>.SuccessAsync(_mapper.Map<WfDynamicAttributeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WfDynamicAttributeDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await wFRepositoryManager.WfDynamicAttributeRepository.GetById(Id);
            if (item == null) return Result<WfDynamicAttributeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            wFRepositoryManager.WfDynamicAttributeRepository.Update(item);
            try
            {
                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WfDynamicAttributeDto>.SuccessAsync(_mapper.Map<WfDynamicAttributeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WfDynamicAttributeDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<WfDynamicAttributeDto>> Update(WfDynamicAttributeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WfDynamicAttributeDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await wFRepositoryManager.WfDynamicAttributeRepository.GetById(entity.Id);

            if (item == null) return await Result<WfDynamicAttributeDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int)session.UserId;
            _mapper.Map(entity, item);

            wFRepositoryManager.WfDynamicAttributeRepository.Update(item);

            try
            {
                await wFRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WfDynamicAttributeDto>.SuccessAsync(_mapper.Map<WfDynamicAttributeDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WfDynamicAttributeDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


    }

}



