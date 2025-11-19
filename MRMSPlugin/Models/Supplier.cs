using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class Supplier
    {
        [JsonProperty("supplier_id")]
        public int SupplierId { get; set; }

        [JsonProperty("supplier_company_id")]
        public int? SupplierCompanyId { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_control_account")]
        public string SupplierControlAccount { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_supplier_type")]
        public string SupplierSupplierType { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_company_name")]
        public string SupplierCompanyName { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_supplier_code")]
        public string SupplierSupplierCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_orderform_supplier_code")]
        public string SupplierOrderformSupplierCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_orderform_supplier_subcode")]
        public string SupplierOrderformSupplierSubcode { get; set; }

        [JsonProperty("supplier_orderform_others_name")]
        public int? SupplierOrderformOthersName { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_registration_number")]
        public string SupplierRegistrationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_company_email")]
        public string SupplierCompanyEmail { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_tax_identification_number")]
        public string SupplierTaxIdentificationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_msic_code")]
        public string SupplierMsicCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_business_activity_description")]
        public string SupplierBusinessActivityDescription { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_tax_registration_number")]
        public string SupplierTaxRegistrationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_tax_code")]
        public string SupplierTaxCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_currency")]
        public string SupplierCurrency { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_credit_term")]
        public string SupplierCreditTerm { get; set; }

        [JsonProperty("supplier_status")]
        public int? SupplierStatus { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_tax_exemption_number")]
        public string SupplierTaxExemptionNumber { get; set; }

        [JsonProperty("supplier_created_at")]
        public DateTime? SupplierCreatedAt { get; set; }

        [JsonProperty("supplier_updated_at")]
        public DateTime? SupplierUpdatedAt { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_contact_type")]
        public string SupplierContactType { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_contact_contact_name")]
        public string SupplierContactContactName { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_contact_format")]
        public string SupplierContactFormat { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_contact_contact_number")]
        public string SupplierContactContactNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("supplier_contact_contact_email")]
        public string SupplierContactContactEmail { get; set; }

        [JsonProperty("supplier_contact_contact_address")]
        public string SupplierContactContactAddress { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_company_code")]
        public string CompanyCompanyCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_company_name")]
        public string CompanyCompanyName { get; set; }

        [MaxLength(100)]
        [JsonProperty("company_ssm")]
        public string CompanySsm { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_director_name")]
        public string CompanyDirectorName { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_email")]
        public string CompanyEmail { get; set; }

        [JsonProperty("company_address")]
        public string CompanyAddress { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_website")]
        public string CompanyWebsite { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_phone1")]
        public string CompanyPhone1 { get; set; }

        [MaxLength(255)]
        [JsonProperty("company_phone2")]
        public string CompanyPhone2 { get; set; }

        [JsonProperty("company_customer_running_number")]
        public int CompanyCustomerRunningNumber { get; set; }

        [JsonProperty("company_supplier_running_number")]
        public int CompanySupplierRunningNumber { get; set; }
    }
}