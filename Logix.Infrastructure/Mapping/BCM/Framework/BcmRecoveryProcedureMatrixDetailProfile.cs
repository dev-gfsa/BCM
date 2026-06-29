using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixDetailProfile : Profile //RecoveryProcedureMatrixDetail 
    {
        public BcmRecoveryProcedureMatrixDetailProfile()
        {
            CreateMap<BcmRecoveryProcedureMatrixDetailDto, BcmRecoveryProcedureMatrixDetail>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmRecoveryProcedureMatrixDetailAddDto, BcmRecoveryProcedureMatrixDetail>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmRecoveryProcedureMatrixDetailEditDto, BcmRecoveryProcedureMatrixDetail>().ReverseMap();
        }
    }
}
