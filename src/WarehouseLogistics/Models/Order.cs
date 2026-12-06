using System;

namespace WarehouseLogistics.Models
{
    public enum OrderPriority
    {
        Standard = 1,
        Express = 2,
        VIP = 3
    }

    public class CustomerDetails
    {
        public string CustomerName { get; private set; }
        public string ShippingAddress { get; private set; }
        public string ContactNumber { get; private set; }

        public CustomerDetails(string customerName, string shippingAddress, string contactNumber)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be empty.");
            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new ArgumentException("Shipping address cannot be empty.");

            CustomerName = customerName;
            ShippingAddress = shippingAddress;
            ContactNumber = contactNumber ?? "N/A";
        }

        public override string ToString()
        {
            return $"{CustomerName} | Addr: {ShippingAddress} | Tel: {ContactNumber}";
        }
    }

    public class Order
    {
        public string OrderId { get; private set; }
        public string ProductSku { get; private set; }
        public int Quantity { get; private set; }
        public OrderPriority Priority { get; private set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; private set; }

        public Order(string orderId, string productSku, int quantity, OrderPriority priority)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("Order ID is required.");
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            OrderId = orderId;
            ProductSku = productSku;
            Quantity = quantity;
            Priority = priority;
            Status = "Pending";
            CreatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{OrderId}] SKU: {ProductSku} (x{Quantity}) | Priority: {Priority} | Status: {Status}";
        }
    }
}