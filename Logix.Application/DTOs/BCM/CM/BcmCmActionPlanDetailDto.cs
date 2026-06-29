using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmActionPlanDetailDto
    {
       
        public long Id { get; set; }

        public string? Task { get; set; }

        public string? Responsibility { get; set; }

        public string? TargetDate { get; set; }

        public string? CompletionDate { get; set; }

        
        public long? BcmCmActionPlanId { get; set; }

        
        public bool IsDeleted { get; set; }

        [StringLength(50)]
        public string? StartDate { get; set; }

       
        public long? BcmCmRequestId { get; set; }

       
        public long? StatusLookUpId { get; set; }

        public string? Description { get; set; }

       
        public long? BcmEmployeesId { get; set; }
    }

    public class BcmCmActionPlanDetailAddDto
    {
       
       

        public string? Task { get; set; }

        public string? Responsibility { get; set; }

        public string? TargetDate { get; set; }

        public string? CompletionDate { get; set; }

        
       

        

       
        public string? StartDate { get; set; }


        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmRequestId { get; set; }

        
        public long? StatusLookUpId { get; set; }

        public string? Description { get; set; }

        
        public long? BcmEmployeesId { get; set; }


    }
    public class ActionPlanDetailAddDto
    {

        public string? Task { get; set; }
        public string? Responsibility { get; set; }
        public string? TargetDate { get; set; }
        public string? CompletionDate { get; set; }



    }
    public class BcmCmActionPlanDetailEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public string? Task { get; set; }

        public string? Responsibility { get; set; }

        public string? TargetDate { get; set; }

        public string? CompletionDate { get; set; }


        public long? BcmCmActionPlanId { get; set; }




        public string? StartDate { get; set; }


        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmRequestId { get; set; }


        public long? StatusLookUpId { get; set; }

        public string? Description { get; set; }


        public long? BcmEmployeesId { get; set; }


    }
    public class BcmCmActionPlanDetailFilterDto
    {

        public string? Task { get; set; } = "";

        public string? Responsibility { get; set; } = "";

        public string? TargetDate { get; set; } = "";

        public string? CompletionDate { get; set; } = "";


        public long? BcmCmActionPlanId { get; set; } = 0;




        public string? StartDate { get; set; } = "";



        public long? BcmCmRequestId { get; set; } = 0;


        public long? StatusLookUpId { get; set; } = 0;

        public string? Description { get; set; } = "";


        public long? BcmEmployeesId { get; set; } = 0;


    }
}
