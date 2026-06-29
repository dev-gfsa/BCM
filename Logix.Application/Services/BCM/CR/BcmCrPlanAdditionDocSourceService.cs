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
    public class BcmCrPlanAdditionDocSourceService : GenericQueryService<BcmCrPlanAdditionDocSource, BcmCrPlanAdditionDocSourceDto, BcmCrPlanAdditionDocSourcesVw>, IBcmCrPlanAdditionDocSourceService //BcmCrPlanAdditionDocSource 
    {
        private readonly IBCMCRRepositoryManager _bcmCrPlanAddDocSourcRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".xlsm", ".xltx", ".xls", ".doc", ".docx", ".dot", ".docm" };
        public BcmCrPlanAdditionDocSourceService(IQueryRepository<BcmCrPlanAdditionDocSource> queryRepository, IBCMCRRepositoryManager crPlanAddDocSourcRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCrPlanAddDocSourcRepositoryManager = crPlanAddDocSourcRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrPlanAdditionDocSourceAddDto>> Add(BcmCrPlanAdditionDocSourceAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrPlanAdditionDocSourceAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");
            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                    {
                        var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);
                        var item = _mapper.Map<BcmCrPlanAdditionDocSource>(entity);
                        item.IsDeleted = false;
                        item.CreatedOn = DateTime.UtcNow;
                        item.CreatedBy = session.UserId;
                        item.SourcesFile = filpath;
                        path = wwwroot + path;
                        filpath = wwwroot + filpath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filpath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                        var result = await _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.AddAndReturn(item);
                        await _bcmCrPlanAddDocSourcRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        return await Result<BcmCrPlanAdditionDocSourceAddDto>.SuccessAsync(_mapper.Map<BcmCrPlanAdditionDocSourceAddDto>(item), "item added successfully");


                    }

                    return await Result<BcmCrPlanAdditionDocSourceAddDto>.FailAsync($"EXP in {GetType()}, Meesage: allowed File Extensions {allowedFileExtensions}");


                }
                else
                {
                    var item = _mapper.Map<BcmCrPlanAdditionDocSource>(entity);
                    item.IsDeleted = false;
                    item.CreatedOn = DateTime.UtcNow;
                    item.CreatedBy = session.UserId;

                    var result = await _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.AddAndReturn(item);
                    await _bcmCrPlanAddDocSourcRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    return await Result<BcmCrPlanAdditionDocSourceAddDto>.SuccessAsync(_mapper.Map<BcmCrPlanAdditionDocSourceAddDto>(item), "item added successfully");

                }

                //return await Result<BcmCrPlanAdditionDocSourceAddDto>.FailAsync($"EXP in {GetType()}, Meesage: File Length is {entity.File?.Length}");

            }
            catch (Exception exc)
            {
                return await Result<BcmCrPlanAdditionDocSourceAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<BcmCrPlanAdditionDocSourceEditDto>> Update(BcmCrPlanAdditionDocSourceEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmCrPlanAdditionDocSourceEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            _mapper.Map(entity, item);
            item.ModifiedBy = session.UserId;
            item.ModifiedOn = DateTime.UtcNow;

            // if (string.IsNullOrEmpty(entity.File))

            if (entity.File != null && entity.File.Length > 0)

                if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.IndexOf('.'))))
                {

                    var filpath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "-" + entity.File.FileName);

                    item.SourcesFile = filpath;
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

                _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.Update(item);
                await _bcmCrPlanAddDocSourcRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmCrPlanAdditionDocSourceEditDto>.SuccessAsync(_mapper.Map<BcmCrPlanAdditionDocSourceEditDto>(item), $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanAdditionDocSourceEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanAdditionDocSourceDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.Update(item);
            try
            {
                await _bcmCrPlanAddDocSourcRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanAdditionDocSourceDto>.SuccessAsync(_mapper.Map<BcmCrPlanAdditionDocSourceDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanAdditionDocSourceDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanAdditionDocSourceDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanAddDocSourcRepositoryManager.BcmCrPlanAdditionDocSourceRepository.Update(item);

            try

            {
                await _bcmCrPlanAddDocSourcRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanAdditionDocSourceDto>.SuccessAsync(_mapper.Map<BcmCrPlanAdditionDocSourceDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanAdditionDocSourceDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

