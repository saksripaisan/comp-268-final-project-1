using Azure.Core;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPersonRepository _personRepo;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepo, IPersonRepository personRepo, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepo;
            _personRepo = personRepo;
            _logger = logger;
        }
        public async Task<CustomerProfileDto?> GetCustomerProfileAsync(int customerId)
        {
            var customer = await _customerRepository.GetCustomerWithProfileAsync(customerId, asNoTracking: true);
            if (customer == null)
            {
                return null;
            }

            return MapToProfileDto(customer);
        }

        public async Task<(bool Success, string? ErrorMessage, CustomerProfileDto? Data)> UpdateCustomerProfileAsync(
       int customerId,
       UpdateCustomerProfileDto request)
        {
            var customer = await _customerRepository.GetCustomerWithProfileAsync(customerId, asNoTracking: false);
            if (customer == null)
            {
                return (false, "NOT_FOUND", null);
            }

            if (request.PhoneNumber != null)
            {
                var phone = request.PhoneNumber.Trim();
                if (string.IsNullOrEmpty(phone))
                {
                    return (false, "PhoneNumber cannot be empty.", null);
                }
                customer.PhoneNumber = phone;
            }

            if (request.FaxNumber != null)
            {
                var fax = request.FaxNumber.Trim();
                customer.FaxNumber = string.IsNullOrEmpty(fax) ? null : fax;
            }

            if (request.DeliveryAddressLine1 != null)
            {
                var addr1 = request.DeliveryAddressLine1.Trim();
                if (string.IsNullOrEmpty(addr1))
                {
                    return (false, "DeliveryAddressLine1 cannot be empty.", null);
                }
                customer.DeliveryAddressLine1 = addr1;
            }

            if (request.DeliveryAddressLine2 != null)
            {
                var addr2 = request.DeliveryAddressLine2.Trim();
                customer.DeliveryAddressLine2 = string.IsNullOrEmpty(addr2) ? null : addr2;
            }

            if (request.DeliveryCityId.HasValue)
            {
                if (!await _customerRepository.CityExistsAsync(request.DeliveryCityId.Value))
                {
                    return (false, $"DeliveryCityId {request.DeliveryCityId.Value} does not exist.", null);
                }
                customer.DeliveryCityId = request.DeliveryCityId.Value;
            }

            if (request.DeliveryPostalCode != null)
            {
                var postal = request.DeliveryPostalCode.Trim();
                if (string.IsNullOrEmpty(postal))
                {
                    return (false, "DeliveryPostalCode cannot be empty.", null);
                }
                customer.DeliveryPostalCode = postal;
            }

            if (request.EmailAddress != null)
            {
                var email = request.EmailAddress.Trim();
                if (string.IsNullOrEmpty(email))
                {
                    return (false, "EmailAddress cannot be empty.", null);
                }
                if (customer.PrimaryContactPerson != null)
                {
                    customer.PrimaryContactPerson.EmailAddress = email;
                }
            }

            await _customerRepository.UpdateCustomerAsync(customer);

            var updated = await _customerRepository.GetCustomerWithProfileAsync(customerId, asNoTracking: true);
            return (true, null, MapToProfileDto(updated ?? customer));
        }
        private static CustomerProfileDto MapToProfileDto(Customer customer)
        {
            return new CustomerProfileDto
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                PrimaryContactName = customer.PrimaryContactPerson?.FullName,
                EmailAddress = customer.PrimaryContactPerson?.EmailAddress,
                PhoneNumber = customer.PhoneNumber,
                FaxNumber = customer.FaxNumber,
                DeliveryAddressLine1 = customer.DeliveryAddressLine1,
                DeliveryAddressLine2 = customer.DeliveryAddressLine2,
                DeliveryCityId = customer.DeliveryCityId,
                DeliveryCityName = customer.DeliveryCity?.CityName,
                DeliveryPostalCode = customer.DeliveryPostalCode
            };
        }
    }
}