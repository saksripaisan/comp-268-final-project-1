using WWI.WebAPI.Data.DTOs;
namespace WWI.WebAPI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerProfileDto?> GetCustomerProfileAsync(int customerId);
        Task<(bool Success, string? ErrorMessage, CustomerProfileDto? Data)> UpdateCustomerProfileAsync(
            int customerId,
            UpdateCustomerProfileDto request);
    }
}
