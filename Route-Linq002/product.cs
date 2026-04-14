namespace Route_Linq002
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }


    public class Customer
    {
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public List<Order> Orders { get; set; } = new();
    }

    public class Order
    {
        public decimal Total { get; set; }
    }
}
