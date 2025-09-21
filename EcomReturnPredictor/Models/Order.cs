namespace EcomReturnPredictor.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string Product { get; set; } = "";
        public decimal Price { get; set; }
        public bool? PredictedReturn { get; set; }
    }
}
