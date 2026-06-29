using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Services.BCM.Framework
{
    public class BcmDocumentService : GenericQueryService<BcmDocument, BcmDocumentDto, BcmDocument>, IBcmDocumentService //Document 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".xlsm", ".xltx", ".xls", ".doc", ".docx", ".dot", ".docm" };

        public BcmDocumentService(IQueryRepository<BcmDocument> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmDocumentAddDto>> Add(BcmDocumentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDocumentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.File.FileName);
                        var item = _mapper.Map<BcmDocument>(entity);

                        item.URL = filePath;
                        item.CreatedBy = session.UserId;
                        item.CreatedOn = DateTime.UtcNow;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }

                        var newEntity = await _bCMFrameworkRepositoryManager.BcmDocumentRepository.AddAndReturn(item);
                        await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        var entityMap = _mapper.Map<BcmDocumentAddDto>(newEntity);

                        return await Result<BcmDocumentAddDto>.SuccessAsync(entityMap, "item added successfully");
                    }
                    return await Result<BcmDocumentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: allowed File Extensions {allowedFileExtensions}");
                }
                return await Result<BcmDocumentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: File Length is {entity.File?.Length}");
            }
            catch (Exception exc)
            {
                return await Result<BcmDocumentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmDocumentEditDto>> Update(BcmDocumentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDocumentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmDocumentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmDocumentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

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

            _bCMFrameworkRepositoryManager.BcmDocumentRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentEditDto>.SuccessAsync(_mapper.Map<BcmDocumentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmDocumentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDocumentRepository.GetById(Id);
            if (item == null) return Result<BcmDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDocumentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentDto>.SuccessAsync(_mapper.Map<BcmDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDocumentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDocumentRepository.GetById(Id);
            if (item == null) return Result<BcmDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDocumentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDocumentDto>.SuccessAsync(_mapper.Map<BcmDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDocumentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
