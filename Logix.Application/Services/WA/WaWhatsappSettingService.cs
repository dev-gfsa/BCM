using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WA;
using Logix.Application.Wrapper;
using Logix.Domain.WA;

namespace Logix.Application.Services.WA
{
    public class WaWhatsappSettingService : IWaWhatsappSettingService
    {
        private readonly IWaRepositoryManager _waRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public WaWhatsappSettingService(IWaRepositoryManager waRepositoryManager, IMapper mapper, ISessionHelper session)
        {
            this._waRepositoryManager = waRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WaWhatsappSettingDto>> Add(WaWhatsappSettingDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaWhatsappSettingDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {//  _waRepositoryManager.WaWhatsappSettingRepository
                //entity.CreatedOn = DateTime.Now;
                var item = _mapper.Map<WaWhatsappSetting>(entity);
                var newEntity = await _waRepositoryManager.WaWhatsappSettingRepository.AddAndReturn(item);

                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WaWhatsappSettingDto>(newEntity);

                return await Result<WaWhatsappSettingDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WaWhatsappSettingDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(WaWhatsappSettingDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaWhatsappSettingDto>>> GetAll(Expression<Func<WaWhatsappSettingDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<WaWhatsappSetting, bool>>>(expression);
                var items = await _waRepositoryManager.WaWhatsappSettingRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<WaWhatsappSettingDto>>(items);
                //if (items == null || items.Any() == false) return await Result<IEnumerable<WaWhatsappSettingDto>>.FailAsync("No Data");
                return await Result<IEnumerable<WaWhatsappSettingDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<WaWhatsappSettingDto>>.FailAsync($"EXP in {this.GetType().Name} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<WaWhatsappSettingDto>>> GetAll(DtRequest dtRequest, Expression<Func<WaWhatsappSettingDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaWhatsappSettingDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _waRepositoryManager.WaWhatsappSettingRepository.GetAll();


            if (items == null) return await Result<IEnumerable<WaWhatsappSettingDto>>.FailAsync("No Data Found");
            var itemMap = _mapper.Map<IEnumerable<WaWhatsappSettingDto>>(items);

            return await Result<IEnumerable<WaWhatsappSettingDto>>.SuccessAsync(itemMap, "records retrieved");
        }

        public Task<IResult<DtResult<WaWhatsappSettingDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<WaWhatsappSettingDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaWhatsappSettingRepository.GetById(Id);
                if (item == null) return Result<WaWhatsappSettingDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaWhatsappSettingDto>(item);
                return await Result<WaWhatsappSettingDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaWhatsappSettingDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<WaWhatsappSettingDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaWhatsappSettingRepository.GetById(Id);
                if (item == null) return Result<WaWhatsappSettingDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaWhatsappSettingDto>(item);
                return await Result<WaWhatsappSettingDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaWhatsappSettingDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }



        //public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        //{
        //    var item = await  _waRepositoryManager.WaWhatsappSettingRepository.GetById(Id);
        //    if (item == null) return Result<WaWhatsappSettingDto>.Fail($"--- there is no Data with this id: {Id}---");
        //    item.IsDeleted = true;
        //     _waRepositoryManager.WaWhatsappSettingRepository.Update(item);
        //    try
        //    {
        //        await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<WaWhatsappSettingDto>.SuccessAsync(_mapper.Map<WaWhatsappSettingDto>(item), " record removed");
        //    }
        //    catch (Exception exp)
        //    {
        //        return await Result<WaWhatsappSettingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        //{
        //    var item = await  _waRepositoryManager.WaWhatsappSettingRepository.GetById(Id);
        //    if (item == null) return Result<WaWhatsappSettingDto>.Fail($"--- there is no Data with this id: {Id}---");
        //    item.IsDeleted = true;
        //    item.ModifiedOn = DateTime.UtcNow;
        //    item.ModifiedBy = session.GetData<SysUser>("user").Id;
        //     _waRepositoryManager.WaWhatsappSettingRepository.Update(item);
        //    try
        //    {
        //        await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<WaWhatsappSettingDto>.SuccessAsync(_mapper.Map<WaWhatsappSettingDto>(item), " record removed");
        //    }
        //    catch (Exception exp)
        //    {
        //        return await Result<WaWhatsappSettingDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        public async Task<IResult<WaWhatsappSettingDto>> Update(WaWhatsappSettingDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaWhatsappSettingDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _waRepositoryManager.WaWhatsappSettingRepository.GetById(entity.Id);

            if (item == null) return await Result<WaWhatsappSettingDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            //item.ModifiedOn = DateTime.UtcNow;
            //item.ModifiedBy = session.GetData<SysUser>("user").Id;
            _mapper.Map(entity, item);

            _waRepositoryManager.WaWhatsappSettingRepository.Update(item);

            try
            {
                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WaWhatsappSettingDto>.SuccessAsync(_mapper.Map<WaWhatsappSettingDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WaWhatsappSettingDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }



    }

}
