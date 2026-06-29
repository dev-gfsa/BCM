using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListRepository : GenericRepository<BcmCmpQualitativeAssessmentCheckList>, IBcmCmpQualitativeAssessmentCheckListRepository

    {
        private readonly ApplicationDbContext _context;
        public BcmCmpQualitativeAssessmentCheckListRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BcmCmpQualitativeAssessmentCheckListDto>> GetQualitativeAssessment(long Crisis)
        {
            var items = await (from Qua in _context.BcmCmpQualitativeAssessmentCheckLists
                               where Qua.IsDeleted == false && Qua.CrisesEventId == Crisis
                               join item in _context.BcmCmpQualitativeAssessmentCheckListItem.Where(x=>x.IsDeleted==false) on Qua.Id equals item.CheckListId into QualitativeAssessment
                               from listitem in QualitativeAssessment.DefaultIfEmpty()
                               where listitem == null || listitem.IsDeleted == false
                               group new { Qua, listitem } by new { Qua.Id, Qua.Name, Qua.Description } into grouped
                               select new BcmCmpQualitativeAssessmentCheckListDto()
                               {
                                   Id = grouped.Key.Id,
                                   Name = grouped.Key.Name,
                                   Description = grouped.Key.Description,
                                   QualitativeAssessmentCheckListItem = grouped
                                       .Where(x => x.listitem != null)
                                       .Select(x => new BcmCmpQualitativeAssessmentCheckListItemDto()
                                       {
                                           Id = x.listitem.Id,
                                           Description = x.listitem.Description,
                                           Crisis = x.listitem.Crisis,
                                           Incident = x.listitem.Incident,
                                           Comment = x.listitem.Comment,
                                           CheckListId = x.listitem.CheckListId,
                                           IsDeleted = x.listitem.IsDeleted
                                       }).ToList()
                               }).ToListAsync();

            return items;
        }
    }
}
