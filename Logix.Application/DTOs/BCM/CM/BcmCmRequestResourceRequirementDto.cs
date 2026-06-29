using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmRequestResourceRequirementDto
    {

       
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

       
        public long? BcmCmRequestsId { get; set; }

        public long? ResourceCategoryId { get; set; }

      
        public bool IsDeleted { get; set; }
    }

    public class BcmCmRequestResourceRequirementAddDto
    {


        [Required]
        
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(1,int.MaxValue)]
        public long? BcmCmRequestsId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]

        public long? ResourceCategoryId { get; set; }


        
    }
    public class BcmCmRequestResourceRequirementEditDto
    {

        [Required]
        [Range(1, int.MaxValue)]
        public long Id { get; set; }

        [Required]
      
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(1, int.MaxValue)]

        public long? BcmCmRequestsId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public long? ResourceCategoryId { get; set; }


      
    }

    public class BcmCmRequestResourceRequirementFilterDto
    {


        

        public string Name { get; set; } = "";

        public string? Description { get; set; } = "";


        public long? BcmCmRequestsId { get; set; } = 0;

        public long? ResourceCategoryId { get; set; }=0;


       
    }
}
