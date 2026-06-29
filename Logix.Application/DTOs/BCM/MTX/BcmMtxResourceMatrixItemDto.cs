using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.MTX
{
    public partial class BcmMtxResourceMatrixItemDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        [Column("People_headcount")]
        public string? PeopleHeadcount { get; set; }

        public string? PremisesPhysicalFacilities { get; set; }

        public string? PremisesUtilities { get; set; }

        public string? PremisesFurniture { get; set; }

        public string? PremisesOther { get; set; }

        [Column("ITComputers")]
        public string? Itcomputers { get; set; }

        [Column("ITNetworkApplications")]
        public string? ItnetworkApplications { get; set; }

        [Column("ITApplicationsInstalled")]
        public string? ItapplicationsInstalled { get; set; }

        public string? TelephonesMobilesTabs { get; set; }

        [Column("FAX")]
        public string? Fax { get; set; }

        [Column("ITInternetLAN_Connectivity")]
        public string? ItinternetLanConnectivity { get; set; }

        [Column("ITOther")]
        public string? Itother { get; set; }

        [Column("ITPeripherals")]
        public string? Itperipherals { get; set; }

        public string? SafetyResources { get; set; }

        public string? VitalInformationrequired { get; set; }

        public string? ExternalServices { get; set; }

        public string? Transport { get; set; }

        public string? Logistic { get; set; }

        public string? Opex { get; set; }

        public string? Capex { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxResourceMatrixItemEditDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        [Column("People_headcount")]
        public string? PeopleHeadcount { get; set; }

        public string? PremisesPhysicalFacilities { get; set; }

        public string? PremisesUtilities { get; set; }

        public string? PremisesFurniture { get; set; }

        public string? PremisesOther { get; set; }

        [Column("ITComputers")]
        public string? Itcomputers { get; set; }

        [Column("ITNetworkApplications")]
        public string? ItnetworkApplications { get; set; }

        [Column("ITApplicationsInstalled")]
        public string? ItapplicationsInstalled { get; set; }

        public string? TelephonesMobilesTabs { get; set; }

        [Column("FAX")]
        public string? Fax { get; set; }

        [Column("ITInternetLAN_Connectivity")]
        public string? ItinternetLanConnectivity { get; set; }

        [Column("ITOther")]
        public string? Itother { get; set; }

        [Column("ITPeripherals")]
        public string? Itperipherals { get; set; }

        public string? SafetyResources { get; set; }

        public string? VitalInformationrequired { get; set; }

        public string? ExternalServices { get; set; }

        public string? Transport { get; set; }

        public string? Logistic { get; set; }

        public string? Opex { get; set; }

        public string? Capex { get; set; }
    }
    public partial class BcmMtxResourceMatrixItemFilterDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        [Column("People_headcount")]
        public string? PeopleHeadcount { get; set; }

        public string? PremisesPhysicalFacilities { get; set; }

        public string? PremisesUtilities { get; set; }

        public string? PremisesFurniture { get; set; }

        public string? PremisesOther { get; set; }

        [Column("ITComputers")]
        public string? Itcomputers { get; set; }

        [Column("ITNetworkApplications")]
        public string? ItnetworkApplications { get; set; }

        [Column("ITApplicationsInstalled")]
        public string? ItapplicationsInstalled { get; set; }

        public string? TelephonesMobilesTabs { get; set; }

        [Column("FAX")]
        public string? Fax { get; set; }

        [Column("ITInternetLAN_Connectivity")]
        public string? ItinternetLanConnectivity { get; set; }

        [Column("ITOther")]
        public string? Itother { get; set; }

        [Column("ITPeripherals")]
        public string? Itperipherals { get; set; }

        public string? SafetyResources { get; set; }

        public string? VitalInformationrequired { get; set; }

        public string? ExternalServices { get; set; }

        public string? Transport { get; set; }

        public string? Logistic { get; set; }

        public string? Opex { get; set; }

        public string? Capex { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
