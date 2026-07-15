using System;
using System.Collections.Generic;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class Lead
    {
        public Lead()
        {
            Correspondent = new HashSet<Correspondent>();
        }

        public long LeadId { get; set; }
        public Guid LeadGuid { get; set; }
        public long PersonId { get; set; }
        public int InstitutionId { get; set; }
        public int LeadSourceTypeId { get; set; }
        public int? MediaPlanItemId { get; set; }
        public int? EngagementId { get; set; }
        public decimal? IsleadId { get; set; }
        public string SalesforceId { get; set; }
        public string LegacyGpleadId { get; set; }
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string CountryCode { get; set; }
        public string PostalCode { get; set; }
        public int? IsprogramProductId { get; set; }
        public int? EducationLevelId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime SystemCreatedDate { get; set; }
        public int LeadStatusId { get; set; }
        public int? LeadSubStatusId { get; set; }
        public string ClosedReasonCode { get; set; }
        public int LeadStateId { get; set; }
        public string LeadOwner { get; set; }
        public bool IsScrub { get; set; }
        public bool IsTest { get; set; }
        public string UtmChannel { get; set; }
        public string UtmVendor { get; set; }
        public string UtmCampaign { get; set; }
        public string Notes { get; set; }
        public bool HasOptedOutOfEmail { get; set; }
        public string StartTerm { get; set; }
        public DateTime? SfupdatedDate { get; set; }
        public decimal? Cpl { get; set; }

        public virtual ICollection<Correspondent> Correspondent { get; set; }
    }
}
