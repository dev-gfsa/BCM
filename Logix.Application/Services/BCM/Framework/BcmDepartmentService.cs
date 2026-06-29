using System.Collections.Generic;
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
    public class BcmDepartmentService : GenericQueryService<BcmDepartment, BcmDepartmentDto, BcmDepartment>, IBcmDepartmentService //Department 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmDepartmentService(IQueryRepository<BcmDepartment> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmDepartmentAddDto>> Add(BcmDepartmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDepartmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmDepartment>(entity);


                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmDepartmentAddDto>(newEntity);


                return await Result<BcmDepartmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmDepartmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmDepartmentEditDto>> Update(BcmDepartmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmDepartmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmDepartmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmDepartmentRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDepartmentEditDto>.SuccessAsync(_mapper.Map<BcmDepartmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmDepartmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDepartmentDto>.SuccessAsync(_mapper.Map<BcmDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetById(Id);
            if (item == null) return Result<BcmDepartmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            var parent = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetOne(p => p.ParentId == Id);
            if (parent != null) return Result<BcmDepartmentDto>.Fail($"--- there is related Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmDepartmentRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmDepartmentDto>.SuccessAsync(_mapper.Map<BcmDepartmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmDepartmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<List<DepartmentTreeDto>>> GetDepartmentTree(CancellationToken cancellationToken=default)
        {

            
            List<DepartmentTreeDto> li= new List<DepartmentTreeDto>();

            try
            {
               

                var list = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetAll(x => x.Id == x.ParentId && x.IsDeleted==false || (x.ParentId==null && x.IsDeleted==false));

                foreach (var item in list)
                {
                    var vw = new DepartmentTreeDto()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Description = item.Description,
                        
                        Children= await GetChildren(item.Id)

                    };
                    li.Add(vw);

                }




                return await Result<List<DepartmentTreeDto>>.SuccessAsync(li, " record retrieved ");
            }
            catch (Exception exp)
            {
                return await Result<List<DepartmentTreeDto>>.FailAsync($"EXP in get Tree  at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        private async Task<List<DepartmentTreeDto>> GetChildren(long ParentId)
        {
            try
            {
                List<DepartmentTreeDto> li = new List<DepartmentTreeDto>();

                var list = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository.GetAll(x => x.ParentId == ParentId && x.Id != ParentId && x.IsDeleted==false);
                if (list.Count() == 0)
                {
                    return li;
                }
               

                foreach (var item in list)
                {
                    var vw = new DepartmentTreeDto()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Description = item.Description,

                        Children = await GetChildren(item.Id),

                    };
                    li.Add(vw);

                }

                return li;
            }
            catch (Exception exp)
            {
                throw new Exception();
            }


        }


    }
}
