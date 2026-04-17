using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Domain.Entities
{
    public enum OrderStatus { New, Paid, Cancelled }

    public class Order : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public User Customer { get; set; } = null!;
        public OrderStatus Status { get; set; } = OrderStatus.New;
        public decimal TotalPrice { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal PriceAtMoment { get; set; } // Цена фиксируется в момент заказа
    }
}
