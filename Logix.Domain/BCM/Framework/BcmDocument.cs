using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Documents")]
    public partial class BcmDocument : BaseTraceEntity //BcmDocument 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ExpiryDate { get; set; }
        public string? AccessPermission { get; set; }
        public string? URL { get; set; }
        public long? Status { get; set; }
        public string? Version { get; set; }
        public string? DateReviewed { get; set; }
        public string? DateApproved { get; set; }

        public long? DocumentTypeId { get; set; } //BcmLookupData
        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmLocationId { get; set; } //BcmLocation
        public virtual BcmLookupData? DocumentType { get; set; }
        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmLocation? BcmLocation { get; set; }
    }
}
