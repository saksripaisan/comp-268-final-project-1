using System.ComponentModel.DataAnnotations;

nusing System.ComponentModel.DataAnnotations;

namespace WWI.WebAPI.Data.DTOs
{
    public class UpdateCustomerProfileDto
    {
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(20)]
        public string? FaxNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(256)]
        public string? EmailAddress { get; set; }

        [MaxLength(60)]
        public string? DeliveryAddressLine1 { get; set; }

        [MaxLength(60)]
        public string? DeliveryAddressLine2 { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A valid DeliveryCityId is required.")]
        public int? DeliveryCityId { get; set; }

        [MaxLength(10)]
        public string? DeliveryPostalCode { get; set; }
    }
}
