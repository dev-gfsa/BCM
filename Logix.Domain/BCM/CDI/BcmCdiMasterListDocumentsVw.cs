using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiMasterListDocumentsVw
    {
        public long Id { get; set; }

        public string? DocumentNo { get; set; }

        public long? DocumentTypesId { get; set; }

        public string? TypeName { get; set; }

        public string? TypeDescription { get; set; }

        public string? DocumentTitle { get; set; }

        public long? DepartmenId { get; set; }

        public string? DepName { get; set; }

        public string? RevisionNo { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EffectiveFrom { get; set; }

        public bool? IsDeleted { get; set; }
        public string? URL { get; set; }
    }

}
