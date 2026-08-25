namespace OrderService.Model
{
    public class Order
    {
        public int OrderID { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
    }
}
