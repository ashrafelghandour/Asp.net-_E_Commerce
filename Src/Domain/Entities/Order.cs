
using Domain.Enums;

namespace Domain.Entities;

public partial class Order
{

    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; } 

    public string Status { get; set; } = OrderStatus.Pending.ToString();

    public decimal SubTotal { get; set; }
    public decimal ShippingCost { get; set; }

    public decimal Tax { get; set; }

    public decimal TotalAmount { get; set; }

    public string ShippingAddress { get; set; } = null!;

    public string BillingAddress { get; set; } = null!;

    public string PaymentMethod { get; set; } = null!;

    public string? PaymentTransactionId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ShippedDate;
    public string? TrackingNumber { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;

}
