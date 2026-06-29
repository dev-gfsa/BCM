using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.WF
{
    public class WfAppGroupDto
    {
        public long? Id { get; set; }

        [StringLength(2500)]
        public string? Name { get; set; }

        [StringLength(2500)]
        public string? Name2 { get; set; }


        public long? SystemId { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        public int? SortNo { get; set; }

        [StringLength(2500)]
        public string? Code { get; set; }

        [StringLength(2500)]
        public string? Note { get; set; }
    }

    public class WfAppGroupEditDto
    {
        public long Id { get; set; }

        [StringLength(2500)]
        public string? Name { get; set; }

        [StringLength(2500)]
        public string? Name2 { get; set; }

        public long? SystemId { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public int? SortNo { get; set; }

        [StringLength(2500)]
        public string? Code { get; set; }

        [StringLength(2500)]
        public string? Note { get; set; }
    }
}
