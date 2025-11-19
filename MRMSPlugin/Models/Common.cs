using Newtonsoft.Json;
using System.Collections.Generic;

namespace MRMSPlugin.Models
{
    public class CommonItem
    {
        [JsonProperty("item_category")]
        public string ItemCategory { get; set; }

        [JsonProperty("item_code")]
        public int ItemCode { get; set; }

        [JsonProperty("dynamic_fields")]
        public Dictionary<string, string> DynamicFields { get; set; }

        [JsonProperty("dynamic_fields_manual")]
        public List<string> DynamicFieldsManual { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("uom")]
        public string Uom { get; set; }

        [JsonProperty("production_code")]
        public string ProductionCode { get; set; }

        [JsonProperty("other_supplier")]
        public string OtherSupplier { get; set; }

        [JsonProperty("order_code")]
        public string OrderCode { get; set; }

        [JsonProperty("unit_cost")]
        public decimal UnitCost { get; set; }

        [JsonProperty("total_cost")]
        public decimal TotalCost { get; set; }

        [JsonProperty("sponsor")]
        public bool Sponsor { get; set; }

        [JsonProperty("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonProperty("total_excluding_tax")]
        public decimal TotalExcludingTax { get; set; }

        [JsonProperty("discount")]
        public decimal Discount { get; set; }

        [JsonProperty("discount_rm")]
        public decimal DiscountRm { get; set; }

        [JsonProperty("tax_code")]
        public string TaxCode { get; set; }

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; }

        [JsonProperty("total_including_tax")]
        public decimal TotalIncludingTax { get; set; }
    }

    public class SalesPerson
    {
        [JsonProperty("sales_person_1")]
        public int SalesPerson1 { get; set; }

        [JsonProperty("sales_person_2")]
        public int? SalesPerson2 { get; set; }

        [JsonProperty("sales_person_3")]
        public int? SalesPerson3 { get; set; }
    }
}
