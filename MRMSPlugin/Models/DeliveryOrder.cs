using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class DeliveryOrder
    {
        [JsonProperty("delivery_order_id")]
        public int DeliveryOrderId { get; set; }

        [MaxLength(255)]
        [JsonProperty("delivery_order_submitter")]
        public string DeliveryOrderSubmitter { get; set; }

        [JsonProperty("delivery_order_order_form_id")]
        public string DeliveryOrderOrderFormId { get; set; }

        [JsonProperty("delivery_order_company_id")]
        public int? DeliveryOrderCompanyId { get; set; }

        [JsonProperty("delivery_order_customer_id")]
        public int? DeliveryOrderCustomerId { get; set; }

        [MaxLength(255)]
        [JsonProperty("delivery_order_delivery_address")]
        public string DeliveryOrderDeliveryAddress { get; set; }

        [MaxLength(255)]
        [JsonProperty("delivery_order_manual_delivery_address")]
        public string DeliveryOrderManualDeliveryAddress { get; set; }

        [JsonProperty("delivery_order_items")]
        public string DeliveryOrderItemsRaw { get; set; }

        [JsonIgnore]
        public List<CommonItem> CommonItem => JsonConvert.DeserializeObject<List<CommonItem>>(DeliveryOrderItemsRaw);

        [MaxLength(20)]
        [JsonProperty("delivery_order_delivery_order_no")]
        public string DeliveryOrderNo { get; set; }

        [JsonProperty("delivery_order_date")]
        public DateTime? DeliveryOrderDate { get; set; }

        [JsonProperty("delivery_order_expiry_date")]
        public DateTime? DeliveryOrderExpiryDate { get; set; }

        [MaxLength(255)]
        [JsonProperty("delivery_order_attention")]
        public string DeliveryOrderAttention { get; set; }

        [MaxLength(20)]
        [JsonProperty("delivery_order_reference_no")]
        public string DeliveryOrderReferenceNo { get; set; }

        [MaxLength(30)]
        [JsonProperty("delivery_order_credit_term")]
        public string DeliveryOrderCreditTerm { get; set; }

        [JsonProperty("delivery_order_project_id")]
        public int? DeliveryOrderProjectId { get; set; }

        [JsonProperty("delivery_order_notes")]
        public string DeliveryOrderNotes { get; set; }

        [JsonProperty("delivery_order_internal_notes")]
        public string DeliveryOrderInternalNotes { get; set; }

        [JsonProperty("delivery_order_terms_and_condition")]
        public string DeliveryOrderTermsAndCondition { get; set; }

        [JsonProperty("delivery_order_exchange_rate")]
        public decimal? DeliveryOrderExchangeRate { get; set; }

        [JsonProperty("delivery_order_subtotal")]
        public decimal? DeliveryOrderSubtotal { get; set; }

        [JsonProperty("delivery_order_tax")]
        public decimal? DeliveryOrderTax { get; set; }

        [JsonProperty("delivery_order_total")]
        public decimal? DeliveryOrderTotal { get; set; }

        [JsonProperty("delivery_order_local_total")]
        public decimal? DeliveryOrderLocalTotal { get; set; }

        [JsonProperty("delivery_order_status")]
        public int? DeliveryOrderStatus { get; set; }

        [JsonProperty("delivery_order_created_at")]
        public DateTime? DeliveryOrderCreatedAt { get; set; }

        [JsonProperty("delivery_order_updated_at")]
        public DateTime? DeliveryOrderUpdatedAt { get; set; }

        [JsonProperty("delivery_order_sales_person")]
        public string DeliveryOrderSalesPersonRaw { get; set; }

        [JsonIgnore]
        public SalesPerson DeliveryOrderSalesPerson => JsonConvert.DeserializeObject<SalesPerson>(DeliveryOrderItemsRaw);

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
