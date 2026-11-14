namespace Store_Management_System.Model
{
    public class Order
    {

        public int UserId { get; set; }
        public int ProductId { get; set; } // M
        public string ProductName { get; set; } //  M
        public double UnitPrice { get; set; }
        public int Quantity { get; set; } // M
        public double TotalPrice // M
        {
            get
            {
                return Quantity * UnitPrice;
            }
        }

        public Order(int userId, int productId, string productName, double unitPrice, int quantity)
        {
            UserId = userId;
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
