using System.Text.Json.Serialization;

namespace WinFormsApp2.Config
{
    public class AppConfig
    {
        public string StoreName { get; set; } = "PC Emporium";
        public string StoreAddress { get; set; } = "";
        public string StorePhone { get; set; } = "";
        public string Currency { get; set; } = "PKR";
        public decimal DefaultTaxRate { get; set; } = 0m;
        public string Industry { get; set; } = "Retail";
    }
}