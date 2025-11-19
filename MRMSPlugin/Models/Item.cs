using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class Item
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("category_id")]
        public int CategoryId { get; set; }

        [MaxLength(50)]
        [JsonProperty("item_code")]
        public string ItemCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("item_description")]
        public string ItemDescription { get; set; }

        [JsonProperty("item_uom")]
        public string ItemUom { get; set; }

        [MaxLength(20)]
        [JsonProperty("supply_tax_code")]
        public string SupplyTaxCode { get; set; }

        [MaxLength(20)]
        [JsonProperty("purchase_tax_code")]
        public string PurchaseTaxCode { get; set; }

        [MaxLength(20)]
        [JsonProperty("tariff_code")]
        public string TariffCode { get; set; }

        [JsonProperty("item_details")]
        public string ItemDetails { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
