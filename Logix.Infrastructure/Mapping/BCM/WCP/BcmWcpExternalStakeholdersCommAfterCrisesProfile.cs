using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommAfterCrisesProfile : Profile //BcmWcpExternalStakeholdersCommAfterCrises 
    {
        public BcmWcpExternalStakeholdersCommAfterCrisesProfile()
        {
            CreateMap<BcmWcpExternalStakeholdersCommAfterCrisesDto, BcmWcpExternalStakeholdersCommAfterCrises>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpExternalStakeholdersCommAfterCrisesAddDto, BcmWcpExternalStakeholdersCommAfterCrises>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpExternalStakeholdersCommAfterCrisesEditDto, BcmWcpExternalStakeholdersCommAfterCrises>().ReverseMap();
        }
    }


}

