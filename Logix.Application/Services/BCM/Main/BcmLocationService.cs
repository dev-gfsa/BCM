using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmLocationService : GenericQueryService<BcmLocation, BcmLocationDto, BcmLocation>, IBcmLocationService //BcmLocation 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "Documents\\DocumentFiles";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png" };

        public BcmLocationService(IQueryRepository<BcmLocation> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmLocationAddDto>> Add(BcmLocationAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<BcmLocationAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            var item = _mapper.Map<BcmLocation>(entity);

            try
            {
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.File.FileName);
                        item.DrivingDirectionMap = filePath;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.File.CopyToAsync(stream);
                        }
                    }
                    else
                    {
                        return await Result<BcmLocationAddDto>.FailAsync($"EXP in {GetType()}, Message: allowed File Extensions are {string.Join(", ", allowedFileExtensions)}");
                    }
                }


                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmLocationRepository.AddAndReturn(item);
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmLocationAddDto>(newEntity);
                return await Result<BcmLocationAddDto>.SuccessAsync(entityMap, "Item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<BcmLocationAddDto>.FailAsync($"EXP in {this.GetType()}, Message: {exc.Message}");
            }
        }

        public async Task<IResult<BcmLocationEditDto>> Update(BcmLocationEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmLocationEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmLocationRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmLocationEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            if (string.IsNullOrEmpty(entity.DrivingDirectionMap))
                if (entity.File != null && entity.File.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.File.FileName.Substring(entity.File.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.File.FileName);
                        item.DrivingDirectionMap = filePath;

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


            _bCMMainRepositoryManager.BcmLocationRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLocationEditDto>.SuccessAsync(_mapper.Map<BcmLocationEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmLocationEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmLocationRepository.GetById(Id);
            if (item == null) return Result<BcmLocationDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmLocationRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLocationDto>.SuccessAsync(_mapper.Map<BcmLocationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmLocationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmLocationRepository.GetById(Id);
            if (item == null) return Result<BcmLocationDto>.Fail($"--- there is no Data with this id: {Id}---");

            //var parent = await _bCMMainRepositoryManager.BcmLocationRepository.GetOne(p => p.ParentId == Id);
            //if (parent != null) return Result<BcmLocationDto>.Fail($"--- there is related Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmLocationRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLocationDto>.SuccessAsync(_mapper.Map<BcmLocationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmLocationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
