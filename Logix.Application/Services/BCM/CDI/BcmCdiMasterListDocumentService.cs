using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CDI;
using Logix.Application.Interfaces.IServices.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CDI;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Services.BCM.CDI
{


    public class BcmCdiMasterListDocumentService : GenericQueryService<BcmCdiMasterListDocument, BcmCdiMasterListDocumentDto, BcmCdiMasterListDocumentsVw>, IBcmCdiMasterListDocumentService //Document 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager; 
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".xlsm", ".xltx", ".xls", ".doc", ".docx", ".dot", ".docm" };

        public BcmCdiMasterListDocumentService(IQueryRepository<BcmCdiMasterListDocument> queryRepository, IBCMCDIRepositoryManager _bcmCdiRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
           this._bcmCdiRepositoryManager = _bcmCdiRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiMasterListDocumentAddDto>> Add(BcmCdiMasterListDocumentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiMasterListDocumentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.File.FileName);
                        var item = _mapper.Map<BcmCdiMasterListDocument>(entity);

                        item.URL = filePath;
                        item.CreateBy = session.UserId;
                        item.CreateOn = DateTime.UtcNow;
                        item.IsDeleted=false;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                        var newEntity = await _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.AddAndReturn(item);
                        await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        var entityMap = _mapper.Map<BcmCdiMasterListDocumentAddDto>(newEntity);

                        return await Result<BcmCdiMasterListDocumentAddDto>.SuccessAsync(entityMap, "item added successfully");
                    }
                    return await Result<BcmCdiMasterListDocumentAddDto>.FailAsync($"EXP in {GetType()}, Message: allowed File Extensions {allowedFileExtensions}");
                }
                return await Result<BcmCdiMasterListDocumentAddDto>.FailAsync($"EXP in {GetType()}, Message: File Length is {entity.File?.Length}");
            }
            catch (Exception exc)
            {
                return await Result<BcmCdiMasterListDocumentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiMasterListDocumentEditDto>> Update(BcmCdiMasterListDocumentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiMasterListDocumentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiMasterListDocumentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;
            _mapper.Map(entity, item);

            if (string.IsNullOrEmpty(entity.URL))
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.File.FileName);
                        item.URL = filePath;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }
                    }
                }

            _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListDocumentEditDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListDocumentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiMasterListDocumentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.GetById(Id);
            if (item == null) return Result<BcmDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListDocumentDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiMasterListDocumentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.GetById(Id);
            if (item == null) return Result<BcmCdiMasterListDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiMasterListDocumentRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListDocumentDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiMasterListDocumentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
