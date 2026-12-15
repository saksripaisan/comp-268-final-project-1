namespace WWI.WebAPI.Data.DTOs
{
    public class CustomerProfileDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? PrimaryContactName { get; set; }
        public string? EmailAddress { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? FaxNumber { get; set; }

        public string DeliveryAddressLine1 { get; set; } = string.Empty;
        public string? DeliveryAddressLine2 { get; set; }
        public int DeliveryCityId { get; set; }
        public string? DeliveryCityName { get; set; }
        public string DeliveryPostalCode { get; set; } = string.Empty;
    }
}
