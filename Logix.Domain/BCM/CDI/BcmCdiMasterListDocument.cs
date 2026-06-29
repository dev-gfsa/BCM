using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CDI
{
    [Table("BCM_CDI_MasterListDocuments")]
    public partial class BcmCdiMasterListDocument
    {
        [Key]
        public long Id { get; set; }
        public string? DocumentNo { get; set; }
        public long? DocumentTypesId { get; set; }
        public string? DocumentTitle { get; set; }
        public long? DepartmenId { get; set; }
        public string? RevisionNo { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? EffectiveFrom { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
        public string? URL { get; set; }

    }
}
