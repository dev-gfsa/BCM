using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysVatGroupService : GenericQueryService<SysVatGroup, SysVatGroupDto, SysVatGroupVw>, ISysVatGroupService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;


        public SysVatGroupService(IQueryRepository<SysVatGroup> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<SysVatGroupDto>> Add(SysVatGroupDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysVatGroupDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<SysVatGroup>(entity);
                var newEntity = await _mainRepositoryManager.SysVatGroupRepository.AddAndReturn(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysVatGroupDto>(newEntity);


                return await Result<SysVatGroupDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysVatGroupDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<SysVatGroupEditDto>> Update(SysVatGroupEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysVatGroupEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _mainRepositoryManager.SysVatGroupRepository.GetById(entity.VatId);

            if (item == null) return await Result<SysVatGroupEditDto>.FailAsync($"--- there is no Data with this id: {entity.VatId}---");


            _mapper.Map(entity, item);

            _mainRepositoryManager.SysVatGroupRepository.Update(item);

            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysVatGroupEditDto>.SuccessAsync(_mapper.Map<SysVatGroupEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<SysVatGroupEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysVatGroupRepository.GetById(Id);
            if (item == null) return Result<SysVatGroupDto>.Fail($"--- there is no Data with this id: {Id}---");

            _mainRepositoryManager.SysVatGroupRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysVatGroupDto>.SuccessAsync(_mapper.Map<SysVatGroupDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysVatGroupDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysVatGroupRepository.GetById(Id);
            if (item == null) return Result<SysVatGroupDto>.Fail($"--- there is no Data with this id: {Id}---");

            _mainRepositoryManager.SysVatGroupRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysVatGroupDto>.SuccessAsync(_mapper.Map<SysVatGroupDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysVatGroupDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
