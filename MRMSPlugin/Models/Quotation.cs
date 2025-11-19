using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class Quotation
    {
        [JsonProperty("quotation_id")]
        public int QuotationId { get; set; }

        [MaxLength(255)]
        [JsonProperty("quotation_submitter")]
        public string QuotationSubmitter { get; set; }

        [JsonProperty("quotation_company_id")]
        public int? QuotationCompanyId { get; set; }

        [MaxLength(255)]
        [JsonProperty("quotation_customer_id")]
        public int? QuotationCustomerId { get; set; }

        [MaxLength(255)]
        [JsonProperty("quotation_delivery_address")]
        public string QuotationDeliveryAddress { get; set; }

        [JsonProperty("quotation_manual_delivery_address")]
        public string QuotationManualDeliveryAddress { get; set; }

        [JsonProperty("quotation_items")]
        public string QuotationItemsRaw { get; set; }

        [JsonIgnore]
        public List<CommonItem> QuotationItems => JsonConvert.DeserializeObject<List<CommonItem>>(QuotationItemsRaw);

        [MaxLength(20)]
        [JsonProperty("quotation_quotation_no")]
        public string QuotationQuotationNo { get; set; }

        [JsonProperty("quotation_date")]
        public DateTime? QuotationDate { get; set; }

        [JsonProperty("quotation_expiry_date")]
        public DateTime? QuotationExpiryDate { get; set; }

        [MaxLength(20)]
        [JsonProperty("quotation_reference_no")]
        public string QuotationReferenceNo { get; set; }

        [MaxLength(30)]
        [JsonProperty("quotation_credit_term")]
        public string QuotationCreditTerm { get; set; }

        [JsonProperty("quotation_project_id")]
        public string QuotationProjectId { get; set; }

        [MaxLength(255)]
        [JsonProperty("quotation_attention")]
        public string QuotationAttention { get; set; }

        [JsonProperty("quotation_internal_notes")]
        public string QuotationInternalNotes { get; set; }

        [JsonProperty("quotation_terms_and_condition")]
        public string QuotationTermsAndCondition { get; set; }

        [JsonProperty("quotation_exchange_rate")]
        public decimal? QuotationExchangeRate { get; set; }

        [JsonProperty("quotation_notes")]
        public string QuotationNotes { get; set; }

        [JsonProperty("quotation_subtotal")]
        public decimal? QuotationSubtotal { get; set; }

        [JsonProperty("quotation_tax")]
        public decimal? QuotationTax { get; set; }

        [JsonProperty("quotation_total")]
        public decimal? QuotationTotal { get; set; }

        [JsonProperty("quotation_status")]
        public int? QuotationStatus { get; set; }

        [JsonProperty("quotation_created_at")]
        public DateTime? QuotationCreatedAt { get; set; }

        [JsonProperty("quotation_updated_at")]
        public DateTime? QuotationUpdatedAt { get; set; }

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
    }
}
