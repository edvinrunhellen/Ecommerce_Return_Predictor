using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;   // <-- lägg till

namespace EcomReturnPredictor.Models
{
    public class Order
    {
        [Key]
        [Ignore]                // 👈 talar om för CsvHelper att hoppa över Id
        public int Id { get; set; }

        public string Order_ID { get; set; } = "";
        public string Product_ID { get; set; } = "";
        public string User_ID { get; set; } = "";
        public DateTime Order_Date { get; set; }
        public DateTime? Return_Date { get; set; }
        public string Product_Category { get; set; } = "";
        public decimal Product_Price { get; set; }
        public int Order_Quantity { get; set; }
        public string? Return_Reason { get; set; }
        public string Return_Status { get; set; } = "";
        public double? Days_to_Return { get; set; }

        public int User_Age { get; set; }
        public string User_Gender { get; set; } = "";
        public string User_Location { get; set; } = "";
        public string Payment_Method { get; set; } = "";
        public string Shipping_Method { get; set; } = "";
        public decimal Discount_Applied { get; set; }
    }
}
