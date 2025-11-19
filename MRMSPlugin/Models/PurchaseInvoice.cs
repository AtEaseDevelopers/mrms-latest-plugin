using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MRMSPlugin.Models
{
    public class PurchaseInvoice
    {
        [JsonProperty("purchase_invoice_id")]
        public int PurchaseInvoiceId { get; set; }

        [MaxLength(255)]
        [JsonProperty("purchase_invoice_submitter")]
        public string PurchaseInvoiceSubmitter { get; set; }

        [JsonProperty("purchase_invoice_company_id")]
        public int PurchaseInvoiceCompanyId { get; set; }

        [JsonProperty("purchase_invoice_supplier_id")]
        public int PurchaseInvoiceSupplierId { get; set; }

        [MaxLength(50)]
        [JsonProperty("purchase_invoice_invoice_no")]
        public string PurchaseInvoiceInvoiceNo { get; set; }

        [JsonProperty("purchase_invoice_invoice_date")]
        public DateTime PurchaseInvoiceInvoiceDate { get; set; }

        [MaxLength(50)]
        [JsonProperty("purchase_invoice_supplier_iv_no")]
        public string PurchaseInvoiceSupplierIvNo { get; set; }

        [JsonProperty("purchase_invoice_invoice_received_date")]
        public DateTime PurchaseInvoiceInvoiceReceivedDate { get; set; }

        [MaxLength(20)]
        [JsonProperty("purchase_invoice_credit_term")]
        public string PurchaseInvoiceCreditTerm { get; set; }

        [JsonProperty("purchase_invoice_due_date")]
        public DateTime PurchaseInvoiceDueDate { get; set; }

        [MaxLength(255)]
        [JsonProperty("purchase_invoice_remarks")]
        public string PurchaseInvoiceRemarks { get; set; }

        [JsonProperty("purchase_invoice_order_form_id")]
        public string PurchaseInvoiceOrderFormId { get; set; }

        [JsonProperty("purchase_invoice_order_form_data")]
        public object PurchaseInvoiceOrderFormData { get; set; }

        [JsonProperty("purchase_invoice_subtotal")]
        public decimal? PurchaseInvoiceSubtotal { get; set; }

        [JsonProperty("purchase_invoice_local_subtotal")]
        public decimal? PurchaseInvoiceLocalSubtotal { get; set; }

        [JsonProperty("purchase_invoice_tax_amount")]
        public decimal? PurchaseInvoiceTaxAmount { get; set; }

        [JsonProperty("purchase_invoice_local_tax_amount")]
        public decimal? PurchaseInvoiceLocalTaxAmount { get; set; }

        [JsonProperty("purchase_invoice_total_amount")]
        public decimal? PurchaseInvoiceTotalAmount { get; set; }

        [JsonProperty("purchase_invoice_local_total_amount")]
        public decimal? PurchaseInvoiceLocalTotalAmount { get; set; }

        [JsonProperty("purchase_invoice_description")]
        public string PurchaseInvoiceDescription { get; set; }

        [JsonProperty("purchase_invoice_status")]
        public int? PurchaseInvoiceStatus { get; set; }

        [JsonProperty("purchase_invoice_conversion_status")]
        public int? PurchaseInvoiceConversionStatus { get; set; }

        [JsonProperty("purchase_invoice_created_at")]
        public DateTime? PurchaseInvoiceCreatedAt { get; set; }

        [JsonProperty("purchase_invoice_updated_at")]
        public DateTime? PurchaseInvoiceUpdatedAt { get; set; }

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
    }
}
