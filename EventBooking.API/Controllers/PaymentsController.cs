using EventBooking.Application.DTOs.Payments;
using EventBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        /// <summary>
        /// Create a payment intent for a booking
        /// </summary>
        [HttpPost("create-intent/{bookingId}")]
        public async Task<IActionResult> CreatePaymentIntent(int bookingId)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User ID not found in token");

                var paymentIntent = await _paymentService.CreatePaymentIntent(bookingId, userId);
                return Ok(new { success = true, data = paymentIntent });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Booking not found: {ex.Message}");
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Invalid operation: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating payment intent: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Failed to create payment intent" });
            }
        }

        /// <summary>
        /// Confirm payment for a booking
        /// </summary>
        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentRequest request)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User ID not found in token");

                var confirmation = await _paymentService.ConfirmPayment(request.PaymentIntentId, userId);

                if (!confirmation.IsSuccessful)
                    return BadRequest(new { success = false, data = confirmation });

                return Ok(new { success = true, data = confirmation });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Payment not found: {ex.Message}");
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error confirming payment: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Failed to confirm payment" });
            }
        }

        /// <summary>
        /// Refund a payment
        /// </summary>
        [HttpPost("refund/{bookingId}")]
        public async Task<IActionResult> RefundPayment(int bookingId)
        {
            try
            {
                var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User ID not found in token");

                var refund = await _paymentService.RefundPayment(bookingId, userId);
                return Ok(new { success = true, data = refund });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Booking not found: {ex.Message}");
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Invalid operation: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing refund: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Failed to process refund" });
            }
        }

        /// <summary>
        /// Get payment status
        /// </summary>
        [HttpGet("status/{paymentIntentId}")]
        public async Task<IActionResult> GetPaymentStatus(string paymentIntentId)
        {
            try
            {
                var status = await _paymentService.GetPaymentStatus(paymentIntentId);
                return Ok(new { success = true, data = status });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting payment status: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Failed to get payment status" });
            }
        }

        /// <summary>
        /// Webhook endpoint for Stripe events (no authorization required)
        /// </summary>
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> HandleWebhook()
        {
            try
            {
                var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
                var signature = HttpContext.Request.Headers["Stripe-Signature"];

                if (string.IsNullOrEmpty(signature))
                    return BadRequest("Missing Stripe-Signature header");

                var isValid = await _paymentService.ValidateWebhookSignature(json, signature);
                if (!isValid)
                    return Unauthorized("Invalid webhook signature");

                await _paymentService.ProcessWebhookEvent(json);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing webhook: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Failed to process webhook" });
            }
        }
    }

    public class ConfirmPaymentRequest
    {
        public string PaymentIntentId { get; set; } = string.Empty;
    }
}
