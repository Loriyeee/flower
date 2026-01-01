namespace FLOWER.Models
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductSpec { get; set; }
        public string ImageName { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }

        public int Subtotal => Price * Quantity;
    }
}
