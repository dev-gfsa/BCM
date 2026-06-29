using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;

namespace Logix.Application.Services
{
    public class GenericQueryService<TModel, TDto> : IGenericQueryService<TDto> where TModel : class where TDto : class
    {
        private IQueryRepository<TModel> queryRepository;
        private IMapper _mapper;

        public GenericQueryService(IQueryRepository<TModel> queryRepository, IMapper mapper)
        {
            this.queryRepository = queryRepository;
            _mapper = mapper;
        }


        public async Task<IResult<IEnumerable<TDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await queryRepository.GetAll();


                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr, include);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr, includes);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, string include1, string include2, string include3, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr, include, include1, include2, include3);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, int skip, int take, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr, include, skip, take);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, int skip, int take, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapExpr, skip, take);
                if (items == null) return await Result<IEnumerable<TDto>>.FailAsync("No Data Found");
                var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                var items = await queryRepository.GetAll(mapExpr);
                if (items == null) return await Result<IEnumerable<R>>.FailAsync("No Data Found");
                return await Result<IEnumerable<R>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<R>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapSelectExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var items = await queryRepository.GetAll(mapSelectExpr, mapExpr);
                if (items == null) return await Result<IEnumerable<R>>.FailAsync("No Data Found");
                return await Result<IEnumerable<R>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<R>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var item = await queryRepository.GetOne(mapExpr);
                if (item == null) return Result<TDto>.Fail($"--- there is no Data found ---");
                var newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, string include, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var item = await queryRepository.GetOne(mapExpr, include);
                if (item == null) return Result<TDto>.Fail($"--- there is no Data found ---");
                var newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var item = await queryRepository.GetOne(mapExpr, includes);
                if (item == null) return Result<TDto>.Fail($"--- there is no Data found ---");
                var newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<R>> GetOne<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapSelectExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                var mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                var item = await queryRepository.GetOne(mapSelectExpr, mapExpr);
                if (item == null) return Result<R>.Fail($"--- there is no Data found ---");
                return await Result<R>.SuccessAsync(item, "");

            }
            catch (Exception ex)
            {
                return Result<R>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<TDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await queryRepository.GetById(Id);
                if (item == null) return Result<TDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TEditDto>> GetForUpdate<TEditDto>(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await queryRepository.GetById(Id);
                if (item == null) return Result<TEditDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<TEditDto>(item);
                return await Result<TEditDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TEditDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TEditDto>> GetForUpdate<TEditDto>(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await queryRepository.GetById(Id);
                if (item == null) return Result<TEditDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<TEditDto>(item);
                return await Result<TEditDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TEditDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<TDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await queryRepository.GetById(Id);
                if (item == null) return Result<TDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

    }

    public class GenericQueryService<TModel, TDto, TView> : GenericQueryService<TModel, TDto>, IGenericQueryService<TDto, TView> where TModel : class where TDto : class where TView : class
    {
        private IQueryRepository<TModel> queryRepository;
        private IMapper _mapper;

        public GenericQueryService(IQueryRepository<TModel> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
            this.queryRepository = queryRepository;
            _mapper = mapper;
        }

        public async Task<IResult<IEnumerable<TView>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await queryRepository.GetAllFrom<TView>();


                if (items == null) return await Result<IEnumerable<TView>>.FailAsync("No Data Found");
                // var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TView>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TView>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<TView>>> GetAllVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await queryRepository.GetAllFrom<TView>(expression);
                if (items == null) return await Result<IEnumerable<TView>>.FailAsync("No Data Found");

                return await Result<IEnumerable<TView>>.SuccessAsync(items, "records retrieved");

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TView>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<TView>> GetOneVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await queryRepository.GetOneFrom<TView>(expression);
                if (item == null) return Result<TView>.Fail($"--- there is no Data found ---");
                return await Result<TView>.SuccessAsync(item, "");

            }
            catch (Exception ex)
            {
                return Result<TView>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

    }
}
