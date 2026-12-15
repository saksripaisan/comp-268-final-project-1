using WWI.WebAPI.Data;
using WWI.WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<CustomerRepository> _logger;

        public CustomerRepository(WideWorldContext context, ILogger<CustomerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<Customer?> GetCustomerWithProfileAsync(int customerId, bool asNoTracking = true)
        {
            try
            {
                var query = _context.Customers
                    .Include(c => c.DeliveryCity)
                    .Include(c => c.PrimaryContactPerson)
                    .AsQueryable();

                if (asNoTracking)
                {
                    query = query.AsNoTracking();
                }

                return await query.FirstOrDefaultAsync(c => c.CustomerId == customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for customer {CustomerId}.", customerId);
                throw;
            }
        }

        public async Task<bool> CityExistsAsync(int cityId)
        {
            return await _context.Cities.AnyAsync(c => c.CityId == cityId);
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            try
            {
                _context.Customers.Update(customer);
                var affected = await _context.SaveChangesAsync();
                return affected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer {CustomerId}.", customer.CustomerId);
                throw;
            }
        }
    }
}
