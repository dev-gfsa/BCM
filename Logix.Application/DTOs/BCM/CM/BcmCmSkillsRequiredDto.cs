using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmSkillsRequiredDto
    {
       
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Column("BCM_CM_Requests_Id")]
        public long? BcmCmRequestsId { get; set; }

       

        public bool IsDeleted { get; set; }

        public long? SkillCategoryId { get; set; }
    }

    public class BcmCmSkillsRequiredAddDto
    {


        [Required]
        public string? Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmRequestsId { get; set; }



        public bool IsDeleted { get; set; }

        [Required]
        [Range(1,Int64.MaxValue)]
        public long? SkillCategoryId { get; set; }
    }
    public class BcmCmSkillsRequiredEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        
        public string? Name { get; set; }= null!;

        public string? Description { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmRequestsId { get; set; }




        [Required]
        [Range(1, Int64.MaxValue)]
        public long? SkillCategoryId { get; set; }
    }

    public class BcmCmSkillsRequiredFilterDto
    {



        public string? Name { get; set; } = "";

        public string? Description { get; set; } = "";


        public long? BcmCmRequestsId { get; set; } = 0;



       

        public long? SkillCategoryId { get; set; } = 0;
    }
}
