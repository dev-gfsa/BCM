using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCdiMasterListofRecordsItProfile : Profile //BcmCdiMasterListofRecordsIt 
    {
        public BcmCdiMasterListofRecordsItProfile()
        {
            CreateMap<BcmCdiMasterListofRecordsItDto, BcmCdiMasterListofRecordsIt>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiMasterListofRecordsItAddDto, BcmCdiMasterListofRecordsIt>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiMasterListofRecordsItEditDto, BcmCdiMasterListofRecordsIt>().ReverseMap();
        }
    }
}
