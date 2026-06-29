using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiMasterListofRecordsItDto
    {
        public long Id { get; set; }

        public string? SerialNo { get; set; }

        public string? Description { get; set; }

        public string? FormatNo { get; set; }
        public long? ResponsibilityId { get; set; }
        public long? StorageType { get; set; }
        public long? StorageLoactionId { get; set; }

        public string? RetentionPeriod { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCdiMasterListofRecordsItAddDto
    {
        public string? SerialNo { get; set; }

        public string? Description { get; set; }

        public string? FormatNo { get; set; }
        public long? ResponsibilityId { get; set; }
        public long? StorageType { get; set; }
        public long? StorageLoactionId { get; set; }
        public string? RetentionPeriod { get; set; }
        public bool IsDeleted { get; set; }

    }


    public class BcmCdiMasterListofRecordsItEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public string? SerialNo { get; set; }

        public string? Description { get; set; }

        public string? FormatNo { get; set; }
        public long? ResponsibilityId { get; set; }
        public long? StorageType { get; set; }
        public long? StorageLoactionId { get; set; }

        public string? RetentionPeriod { get; set; }


    }

    public class BcmCdiMasterListofRecordsItFilterDto
    {

        public string? SerialNo { get; set; }
        public string? Description { get; set; }

        public string? FormatNo { get; set; }
        public long? ResponsibilityId { get; set; }
        public long? StorageType { get; set; }
        public long? StorageLoactionId { get; set; }
        public string? RetentionPeriod { get; set; }

    }


}
