using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ShipTrack.Application.DTOs.Shipments;
using ShipTrack.Application.Interfaces;
using ShipTrack.Domain.Entities;

namespace ShipTrack.API.Controllers
{
    [EnableRateLimiting("GeneralPolicy")]
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;
        private readonly IShipmentOwnershipService _shipmentOwnershipService;

        public ShipmentsController(IShipmentService shipmentService, IShipmentOwnershipService shipmentOwnershipService)
        {
            _shipmentService = shipmentService;
            _shipmentOwnershipService = shipmentOwnershipService;
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<IActionResult> CreateShipment(
            [FromBody] CreateShipmentRequest request,
            CancellationToken cancellationToken)
        {
            var shipmentId = await _shipmentService.CreateShipmentAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetShipmentById),
                new { id = shipmentId },
                new { id = shipmentId });
        }


        [Authorize(Roles = "Admin,Staff,Customer")]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShipmentResponse>> GetShipmentById(
            Guid id,
            CancellationToken cancellationToken)
        {
            // 1. Retrieve the shipment.
            var shipment = await _shipmentService.GetByIdAsync(
                id, cancellationToken);

            // 2. Check whether the shipment exists.
            if (shipment is null)
            {
                return NotFound(new
                {
                    message = $"Shipment with ID '{id}' was not found."
                });
            }

            // 3. Check ownership only for Customers.
            if (User.IsInRole("Customer"))
            {
                var userIdValue = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdValue, out var userId))
                {
                    return Unauthorized();
                }

                var canAccess = await _shipmentOwnershipService
                    .CanAccessShipmentAsync(
                        userId, id, cancellationToken);

                if (!canAccess)
                {
                    return NotFound();
                }
            }

            // 4. Admin, Staff, or an authorized Customer gets the shipment.
            return Ok(shipment);
        }



        [Authorize(Roles = "Admin,Staff,Customer")]
        [HttpGet("track/{trackingNumber}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShipmentResponse>> TrackShipment(
            string trackingNumber,
            CancellationToken cancellationToken)
        {
            var shipment = await _shipmentService.GetByTrackingNumberAsync(
                trackingNumber, cancellationToken);

            if (shipment is null)
            {
                return NotFound(new
                {
                    message = "Shipment not found."
                });
            }

            if (User.IsInRole("Customer"))
            {
                var userIdValue = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdValue, out var userId))
                    return Unauthorized();

                var canAccess = await _shipmentOwnershipService
                    .CanAccessShipmentAsync(
                        userId, shipment.Id, cancellationToken);

                if (!canAccess)
                    return NotFound();
            }

            return Ok(shipment);
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] UpdateShipmentStatusRequest request,
            CancellationToken cancellationToken)
        {
            await _shipmentService.UpdateStatusAsync(
                id, request, cancellationToken);

            return NoContent();
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<ShipmentListResponse>>> GetAll(
            [FromQuery] ShipmentQueryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _shipmentService.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(result);
        }



        [Authorize(Roles = "Admin,Staff")]
        [HttpPatch("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(
            Guid id,
            [FromBody] CancelShipmentRequest request,
            CancellationToken cancellationToken)
        {
            await _shipmentService.CancelAsync(
                id, request, cancellationToken);

            return NoContent();
        }


        [Authorize(Roles = "Admin,Staff,Customer")]
        [HttpGet("{id:guid}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStatusHistory(
            Guid id,
            CancellationToken cancellationToken)
        {
            // Verify the shipment exists.
            var shipment = await _shipmentService.GetByIdAsync(
                id, cancellationToken);

            if (shipment is null)
            {
                return NotFound(new
                {
                    message = $"Shipment with ID '{id}' was not found."
                });
            }

            // Customers must be associated with the shipment.
            if (User.IsInRole("Customer"))
            {
                var userIdValue = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdValue, out var userId))
                    return Unauthorized();

                var canAccess = await _shipmentOwnershipService
                    .CanAccessShipmentAsync(userId, id, cancellationToken);

                if (!canAccess)
                    return NotFound();
            }

            // Return history only after authorization succeeds.
            var history = await _shipmentService.GetStatusHistoryAsync(
                id, cancellationToken);

            return Ok(history);
        }

    }
}
