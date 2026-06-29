using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmExternalCommunicationChannelDto
    {

        public long Id { get; set; }

        [Unicode(false)]
        public string? ExtCommunicationChannelName { get; set; } = null!;

        [Unicode(false)]
        public string? ExtComunicationChannelDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmExternalCommunicationChannelEditDto
    {

        public long Id { get; set; }

        [Unicode(false)]
        public string? ExtCommunicationChannelName { get; set; } = null!;

        [Unicode(false)]
        public string? ExtComunicationChannelDescription { get; set; }
    }
    public partial class BcmExternalCommunicationChannelFilterDto
    {

        public long Id { get; set; }

        [Unicode(false)]
        public string? ExtCommunicationChannelName { get; set; } = null!;

        [Unicode(false)]
        public string? ExtComunicationChannelDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
