using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services
{
    public class SysFileService : ISysFileService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public SysFileService(IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session)
        {
            _mainRepositoryManager = mainRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<SysFileDto>> Add(SysFileDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysFileDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                //entity.CreatedOn = DateTime.Now;
                var newEntity = await _mainRepositoryManager.SysFileRepository.AddAndReturn(_mapper.Map<SysFile>(entity));

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysFileDto>(newEntity);

                return await Result<SysFileDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysFileDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(SysFileDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysFileDto>>> GetAll(Expression<Func<SysFileDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<SysFile, bool>>>(expression);
                var items = await _mainRepositoryManager.SysFileRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<SysFileDto>>(items);
                //if (items == null || items.Any() == false) return await Result<IEnumerable<SysFileDto>>.FailAsync("No Data");
                return await Result<IEnumerable<SysFileDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<SysFileDto>>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<SysFileDto>>> GetAll(DtRequest dtRequest, Expression<Func<SysFileDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysFileDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _mainRepositoryManager.SysFileRepository.GetAll();

            var itemMap = _mapper.Map<IEnumerable<SysFileDto>>(items);
            if (items == null) return await Result<IEnumerable<SysFileDto>>.FailAsync("No Data Found");
            return await Result<IEnumerable<SysFileDto>>.SuccessAsync(itemMap, "records retrieved");
        }

        public Task<IResult<DtResult<SysFileDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }


        public async Task<IResult<SysFileDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysFileRepository.GetById(Id);
                if (item == null) return Result<SysFileDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysFileDto>(item);
                return await Result<SysFileDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysFileDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<SysFileDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysFileRepository.GetById(Id);
                if (item == null) return Result<SysFileDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysFileDto>(item);
                return await Result<SysFileDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysFileDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysFileRepository.GetById(Id);
            if (item == null) return Result<SysFileDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            _mainRepositoryManager.SysFileRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFileDto>.SuccessAsync(_mapper.Map<SysFileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysFileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysFileRepository.GetById(Id);
            if (item == null) return Result<SysFileDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.GetData<SysUser>("user").UserId;
            _mainRepositoryManager.SysFileRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFileDto>.SuccessAsync(_mapper.Map<SysFileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysFileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<SysFileDto>> Update(SysFileDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysFileDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _mainRepositoryManager.SysFileRepository.GetById(entity.Id);

            if (item == null) return await Result<SysFileDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            _mapper.Map(entity, item);
            _mainRepositoryManager.SysFileRepository.Update(item);

            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysFileDto>.SuccessAsync(_mapper.Map<SysFileDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<SysFileDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
