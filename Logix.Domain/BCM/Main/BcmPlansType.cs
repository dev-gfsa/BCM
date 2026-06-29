using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_PlansTypes")]
    public partial class BcmPlansType
    {
        [Key]
        public long Id { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
