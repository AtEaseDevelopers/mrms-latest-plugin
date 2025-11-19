using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace MRMSPlugin.Models
{
    public class ChartOfAccount
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("company_id")]
        public int? CompanyId { get; set; }

        [MaxLength(15)]
        [JsonProperty("account_no")]
        public string AccountNo { get; set; }

        [MaxLength(255)]
        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; }

        [MaxLength(255)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [MaxLength(255)]
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime? UpdatedAt { get; set; } 
    }
}
