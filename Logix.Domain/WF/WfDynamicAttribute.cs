using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Logix.Domain.WF
{
    [Table("WF_DynamicAttributes")]
    public partial class WfDynamicAttribute
    {
        [Column("ID")]
        public long Id { get; set; }
        [Key]
        public Guid DynamicAttributeId { get; set; }
        [Column("App_Type_ID")]
        public long? AppTypeId { get; set; }
        public int? DataTypeId { get; set; }
        [StringLength(2000)]
        public string? AttributeName { get; set; }
        public int? SortOrder { get; set; }
        public bool? Required { get; set; }
        [Column("LookUp_Catagories_ID")]
        public int? LookUpCatagoriesId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Step_ID")]
        public long? StepId { get; set; }
        [Column("Default_Value")]
        public string? DefaultValue { get; set; }
        public int? MaxLength { get; set; }
        [Column("Table_ID")]
        public long? TableId { get; set; }
        [StringLength(2000)]
        public string? AttributeName2 { get; set; }
        [Column("LookUp_Type")]
        public int? LookUpType { get; set; }
        [Column("SysLookUp_Catagories_ID")]
        public int? SysLookUpCatagoriesId { get; set; }
        [Column("LookUp_Sql")]
        public string? LookUpSql { get; set; }
        public bool? IsReadOnly { get; set; }
    }
}
