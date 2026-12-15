using WWI.WebAPI.Models;
namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetCustomerWithProfileAsync(int customerId, bool asNoTracking = true);
        Task<bool> CityExistsAsync(int cityId);
        Task<bool> UpdateCustomerAsync(Customer customer);
    }
}
