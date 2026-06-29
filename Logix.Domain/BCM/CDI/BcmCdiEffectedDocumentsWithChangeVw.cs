using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiEffectedDocumentsWithChangeVw
    {
        public long Id { get; set; }

        public long? DocumentId { get; set; }

        public string? DocumentNo { get; set; }

        public string? DocumentTitle { get; set; }

        public string? ChangeRequired { get; set; }

        public string? ChangeJustification { get; set; }

        public long? ChangeReqId { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
