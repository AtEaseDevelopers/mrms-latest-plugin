using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class Customer
    {
        [JsonProperty("customer_id")]
        public int CustomerId { get; set; }

        [JsonProperty("customer_company_id")]
        public int? CustomerCompanyId { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_control_account")]
        public string CustomerControlAccount { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_customer_type")]
        public string CustomerCustomerType { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_company_name")]
        public string CustomerCompanyName { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_branding_name")]
        public string CustomerBrandingName { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_customer_code")]
        public string CustomerCustomerCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_registration_number")]
        public string CustomerRegistrationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_company_email")]
        public string CustomerCompanyEmail { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_tax_identification_number")]
        public string CustomerTaxIdentificationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_tax_registration_number")]
        public string CustomerTaxRegistrationNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_tax_code")]
        public string CustomerTaxCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_currency")]
        public string CustomerCurrency { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_credit_term")]
        public string CustomerCreditTerm { get; set; }

        [JsonProperty("customer_status")]
        public int? CustomerStatus { get; set; }

        [JsonProperty("customer_billing_address")]
        public string CustomerBillingAddress { get; set; }

        [JsonProperty("customer_created_at")]
        public DateTime? CustomerCreatedAt { get; set; }

        [JsonProperty("customer_updated_at")]
        public DateTime? CustomerUpdatedAt { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_contact_type")]
        public string CustomerContactType { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_contact_contact_name")]
        public string CustomerContactContactName { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_contact_format")]
        public string CustomerContactFormat { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_contact_contact_number")]
        public string CustomerContactContactNumber { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_contact_contact_email")]
        public string CustomerContactContactEmail { get; set; }

        [MaxLength(255)]
        [JsonProperty("customer_address_type")]
        public string CustomerAddressType { get; set; }

        [JsonProperty("customer_address_address")]
        public string CustomerAddressAddress { get; set; }

        [MaxLength(40)]
        [JsonProperty("customer_address_address1")]
        public string CustomerAddressAddress1 { get; set; }

        [MaxLength(40)]
        [JsonProperty("customer_address_address2")]
        public string CustomerAddressAddress2 { get; set; }

        [MaxLength(40)]
        [JsonProperty("customer_address_address3")]
        public string CustomerAddressAddress3 { get; set; }

        [MaxLength(40)]
        [JsonProperty("customer_address_address4")]
        public string CustomerAddressAddress4 { get; set; }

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