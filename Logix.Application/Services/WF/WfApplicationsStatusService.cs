using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfApplicationsStatusService : GenericQueryService<WfApplicationsStatus, WfApplicationsStatusDto, WfApplicationsStatusVw>, IWfApplicationsStatusService
    {
        public WfApplicationsStatusService(IQueryRepository<WfApplicationsStatus> queryRepository, IMapper mapper) : base(queryRepository, mapper)
        {
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, int skip, int take, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<WfStepDto, R>> selector, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<WfStepDto, R>> selector, Expression<Func<WfStepDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, string include, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, string include, int skip, int take, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, string include, string include1, string include2, string include3, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepDto>>> GetAll(Expression<Func<WfStepDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<IEnumerable<WfStepsVw>>> GetAllVW(Expression<Func<WfStepsVw, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfStepDto>> GetOne(Expression<Func<WfStepDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<R>> GetOne<R>(Expression<Func<WfStepDto, R>> selector, Expression<Func<WfStepDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfStepDto>> GetOne(Expression<Func<WfStepDto, bool>> expression, string include, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfStepDto>> GetOne(Expression<Func<WfStepDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<WfStepsVw>> GetOneVW(Expression<Func<WfStepsVw, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        Task<IResult<IEnumerable<WfStepDto>>> IGenericQueryService<WfStepDto>.GetAll(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<IResult<IEnumerable<WfStepsVw>>> IGenericQueryService<WfStepDto, WfStepsVw>.GetAllVW(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<IResult<WfStepDto>> IGenericQueryService<WfStepDto>.GetById(int Id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<IResult<WfStepDto>> IGenericQueryService<WfStepDto>.GetById(long Id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
