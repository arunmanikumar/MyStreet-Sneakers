namespace MyStreet.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }


    public Guid UserId { get; set; }

    public User User { get; set; } = null!;


    public string ShippingAddress { get; set; } = string.Empty;

    public string PaymentMethod { get; set; } = string.Empty;

    public string Status { get; set; } = "PLACED";

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }


    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();
}