using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class SalesInvoice
    {
        [JsonProperty("sales_invoice_id")]
        public int SalesInvoiceId { get; set; }

        [MaxLength(255)]
        [JsonProperty("sales_invoice_submitter")]
        public string SalesInvoiceSubmitter { get; set; }

        [JsonProperty("sales_invoice_delivery_order_id")]
        public int? SalesInvoiceDeliveryOrderId { get; set; }

        [JsonProperty("sales_invoice_company_id")]
        public int? SalesInvoiceCompanyId { get; set; }

        [JsonProperty("sales_invoice_customer_id")]
        public int? SalesInvoiceCustomerId { get; set; }

        [JsonProperty("sales_invoice_items")]
        public string SalesInvoiceItemsRaw { get; set; }

        [JsonIgnore]
        public List<CommonItem> SalesInvoiceItems => JsonConvert.DeserializeObject<List<CommonItem>>(SalesInvoiceItemsRaw);

        [MaxLength(20)]
        [JsonProperty("sales_invoice_sales_invoice_no")]
        public string SalesInvoiceSalesInvoiceNo { get; set; }

        [JsonProperty("sales_invoice_date")]
        public DateTime? SalesInvoiceDate { get; set; }

        [JsonProperty("sales_invoice_expiry_date")]
        public DateTime? SalesInvoiceExpiryDate { get; set; }

        [JsonProperty("sales_invoice_exchange_rate")]
        public decimal? SalesInvoiceExchangeRate { get; set; }

        [MaxLength(20)]
        [JsonProperty("sales_invoice_reference_no")]
        public string SalesInvoiceReferenceNo { get; set; }

        [MaxLength(255)]
        [JsonProperty("sales_invoice_attention")]
        public string SalesInvoiceAttention { get; set; }

        [JsonProperty("sales_invoice_internal_notes")]
        public string SalesInvoiceInternalNotes { get; set; }

        [JsonProperty("sales_invoice_terms_and_condition")]
        public string SalesInvoiceTermsAndCondition { get; set; }

        [MaxLength(30)]
        [JsonProperty("sales_invoice_credit_term")]
        public string SalesInvoiceCreditTerm { get; set; }

        [JsonProperty("sales_invoice_project_id")]
        public int? SalesInvoiceProjectId { get; set; }

        [JsonProperty("sales_invoice_notes")]
        public string SalesInvoiceNotes { get; set; }

        [JsonProperty("sales_invoice_subtotal")]
        public decimal? SalesInvoiceSubtotal { get; set; }

        [JsonProperty("sales_invoice_discount")]
        public decimal? SalesInvoiceDiscount { get; set; }

        [JsonProperty("sales_invoice_tax")]
        public decimal? SalesInvoiceTax { get; set; }

        [JsonProperty("sales_invoice_total")]
        public decimal? SalesInvoiceTotal { get; set; }

        [JsonProperty("sales_invoice_local_total")]
        public decimal? SalesInvoiceLocalTotal { get; set; }

        [JsonProperty("sales_invoice_outstanding_amount")]
        public decimal? SalesInvoiceOutstandingAmount { get; set; }

        [JsonProperty("sales_invoice_ar_purchase_id")]
        public int? SalesInvoiceArPurchaseId { get; set; }

        [JsonProperty("sales_invoice_paid_amount")]
        public decimal? SalesInvoicePaidAmount { get; set; }

        [JsonProperty("sales_invoice_knock_off_date")]
        public string SalesInvoiceKnockOffDate { get; set; }

        [JsonProperty("sales_invoice_status")]
        public int? SalesInvoiceStatus { get; set; }

        [JsonProperty("sales_invoice_created_at")]
        public DateTime? SalesInvoiceCreatedAt { get; set; }

        [JsonProperty("sales_invoice_updated_at")]
        public DateTime? SalesInvoiceUpdatedAt { get; set; }

        [JsonProperty("sales_invoice_sales_person")]
        public string SalesInvoiceSalesPerson { get; set; }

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
        public List<CommonItem> DeliveryOrderItems => JsonConvert.DeserializeObject<List<CommonItem>>(DeliveryOrderItemsRaw);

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
