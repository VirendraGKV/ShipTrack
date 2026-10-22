using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShipTrack.Application.DTOs.Customers;
using ShipTrack.Application.Interfaces;
using ShipTrack.Infrastructure.Identity;

namespace ShipTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IShipmentOwnershipService _shipmentOwnershipService;

        public CustomersController(ICustomerService customerService,IShipmentOwnershipService shipmentOwnershipService)
        {
            _customerService = customerService;
            _shipmentOwnershipService = shipmentOwnershipService;
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] CreateCustomerRequest request,
            CancellationToken cancellationToken)
        {
            var customerId = await _customerService.CreateCustomerAsync(
                request, cancellationToken);

            var response = new { id = customerId };

            return CreatedAtAction(
                nameof(GetById),
                new { id = customerId },
                response);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet]
        [ProducesResponseType(typeof(List<CustomerResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CustomerResponse>>> GetAll(
            CancellationToken cancellationToken)
        {
            var customers = await _customerService.GetAllAsync(
                cancellationToken);

            return Ok(customers);
        }

        [Authorize(Roles = "Admin,Staff,Customer")]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponse>> GetById(
     Guid id,
     CancellationToken cancellationToken)
        {
            // Retrieve the customer.
            var customer = await _customerService.GetByIdAsync(
                id, cancellationToken);

            if (customer is null)
            {
                return NotFound(new
                {
                    message = $"Customer with ID '{id}' was not found."
                });
            }

            // Customers can access only their own profile.
            if (User.IsInRole("Customer"))
            {
                var userIdValue = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdValue, out var userId))
                {
                    return Unauthorized();
                }

                // Get the logged-in user's linked CustomerId.
                // Implement this check through a service that resolves
                // ApplicationUser.CustomerId and compares it with id.
                var isOwner = await _shipmentOwnershipService.IsCustomerOwnerAsync(
                                userId,
                                id,
                                cancellationToken);

                if (!isOwner)
                {
                    return NotFound();
                }
            }

            return Ok(customer);
        }
    }
}
