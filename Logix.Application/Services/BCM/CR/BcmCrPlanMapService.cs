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
    public class BcmCrPlanMapService : GenericQueryService<BcmCrPlanMap, BcmCrPlanMapDto, BcmCrPlanMapsVw>, IBcmCrPlanMapService //BcmCrPlanMap 
    {
        private readonly IBCMCRRepositoryManager _bcmCrPlanMapRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".xlsm", ".xltx", ".xls", ".doc", ".docx", ".dot", ".docm" };

        public BcmCrPlanMapService(IQueryRepository<BcmCrPlanMap> queryRepository, IBCMCRRepositoryManager crPlanMapRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCrPlanMapRepositoryManager = crPlanMapRepositoryManager;
            _mapper = mapper;
            this.session = session;


        }
        public async Task<IResult<BcmCrPlanMapAddDto>> Add(BcmCrPlanMapAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrPlanMapAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");
            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                    {
                        var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);
                        var item = _mapper.Map<BcmCrPlanMap>(entity);
                        item.IsDeleted = false;
                        item.CreatedOn = DateTime.UtcNow;
                        item.CreatedBy = session.UserId;
                        item.MapFile = filpath;

                        path = wwwroot + path;
                        filpath = wwwroot + filpath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filpath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                        var result = await _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.AddAndReturn(item);
                        await _bcmCrPlanMapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        return await Result<BcmCrPlanMapAddDto>.SuccessAsync(_mapper.Map<BcmCrPlanMapAddDto>(item), "item added successfully");


                    }

                    return await Result<BcmCrPlanMapAddDto>.FailAsync($"EXP in {GetType()}, Meesage: allowed File Extensions {allowedFileExtensions}");


                }
                else
                {
                    var item = _mapper.Map<BcmCrPlanMap>(entity);
                    item.IsDeleted = false;
                    item.CreatedOn = DateTime.UtcNow;
                    item.CreatedBy = session.UserId;

                    var result = await _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.AddAndReturn(item);
                    await _bcmCrPlanMapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<BcmCrPlanMapAddDto>.SuccessAsync(_mapper.Map<BcmCrPlanMapAddDto>(item), "item added successfully");

                }
                //return await Result<BcmCrPlanMapAddDto>.FailAsync($"EXP in {GetType()}, Meesage: File Length is {entity.File?.Length}");

            }
            catch (Exception exc)
            {
                return await Result<BcmCrPlanMapAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<BcmCrPlanMapEditDto>> Update(BcmCrPlanMapEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmCrPlanMapEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            _mapper.Map(entity, item);
            item.ModifiedBy = session.UserId;
            item.ModifiedOn = DateTime.UtcNow;
            //if (string.IsNullOrEmpty(entity.MapUrl))
            if (entity.File != null && entity.File.Length > 0)

                if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                {

                    var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);

                    item.MapFile = filpath;
                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = session.UserId;

                    path = wwwroot + path;
                    filpath = wwwroot + filpath;

                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    using (var stream = System.IO.File.Create(filpath))
                    {
                        await entity.File.CopyToAsync(stream);
                    }

                }
            try
            {

                _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.Update(item);
                await _bcmCrPlanMapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmCrPlanMapEditDto>.SuccessAsync(_mapper.Map<BcmCrPlanMapEditDto>(item), $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanMapEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanMapDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.Update(item);
            try
            {
                await _bcmCrPlanMapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanMapDto>.SuccessAsync(_mapper.Map<BcmCrPlanMapDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanMapDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanMapDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanMapRepositoryManager.BcmCrPlanMapRepository.Update(item);
            try
            {
                await _bcmCrPlanMapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanMapDto>.SuccessAsync(_mapper.Map<BcmCrPlanMapDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanMapDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

