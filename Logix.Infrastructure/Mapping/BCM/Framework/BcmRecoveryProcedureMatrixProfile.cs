using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixProfile : Profile //RecoveryProcedureMatrix 
    {
        public BcmRecoveryProcedureMatrixProfile()
        {
            CreateMap<BcmRecoveryProcedureMatrixDto, BcmRecoveryProcedureMatrix>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmRecoveryProcedureMatrixAddDto, BcmRecoveryProcedureMatrix>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmRecoveryProcedureMatrixEditDto, BcmRecoveryProcedureMatrix>().ReverseMap();
        }
    }
}
