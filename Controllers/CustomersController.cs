using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Services.Interfaces;
using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private ICustomerService _customerService;
        private ILogger<CustomersController> _logger;

        public CustomersController(ICustomerService service, ILogger<CustomersController> logger)
        {
            _customerService = service;
            _logger = logger;
        }

        //get all customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(200);
        }

        // GET: api/customers/1/profile
        [HttpGet("{customerId:int}/profile")]
        public async Task<ActionResult<CustomerProfileDto>> GetProfile(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("CustomerId must be greater than 0.");
            }

            try
            {
                var profile = await _customerService.GetCustomerProfileAsync(customerId);
                if (profile == null)
                {
                    return NotFound($"Customer {customerId} was not found.");
                }

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for customer {CustomerId}.", customerId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving customer profile.");
            }
        }

        // PUT: api/customers/1/profile
        [HttpPut("{customerId:int}/profile")]
        public async Task<ActionResult<CustomerProfileDto>> UpdateProfile(
            int customerId,
            [FromBody] UpdateCustomerProfileDto request)
        {
            if (customerId <= 0)
            {
                return BadRequest("CustomerId must be greater than 0.");
            }

            try
            {
                var (success, errorMessage, data) = await _customerService.UpdateCustomerProfileAsync(customerId, request);
                if (!success)
                {
                    if (errorMessage == "NOT_FOUND")
                    {
                        return NotFound($"Customer {customerId} was not found.");
                    }

                    return BadRequest(errorMessage);
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for customer {CustomerId}.", customerId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating customer profile.");
            }
        }
    }
}
