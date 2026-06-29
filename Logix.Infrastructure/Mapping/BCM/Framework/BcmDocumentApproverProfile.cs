using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmDocumentApproverProfile : Profile //DocumentApprover 
    {
        public BcmDocumentApproverProfile()
        {
            CreateMap<BcmDocumentApproverDto, BcmDocumentApprover>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmDocumentApproverAddDto, BcmDocumentApprover>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmDocumentApproverEditDto, BcmDocumentApprover>().ReverseMap();
        }
    }
}
