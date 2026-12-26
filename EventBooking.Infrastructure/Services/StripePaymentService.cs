using EventBooking.Application.DTOs.Payments;
using EventBooking.Application.Interfaces.Services;
using EventBooking.Domain.Entities;
using EventBooking.Domain.Enums;
using EventBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using StripeEvent = Stripe.Event;

namespace EventBooking.Infrastructure.Services
{
    public class StripePaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _stripeApiKey;
        private readonly string _stripeWebhookSecret;

        public StripePaymentService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _stripeApiKey = configuration["Stripe:SecretKey"] ?? throw new InvalidOperationException("Stripe:SecretKey is not configured");
            _stripeWebhookSecret = configuration["Stripe:WebhookSecret"] ?? throw new InvalidOperationException("Stripe:WebhookSecret is not configured");

            StripeConfiguration.ApiKey = _stripeApiKey;
        }

        public async Task<PaymentIntentDto> CreatePaymentIntent(int bookingId, string userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found for user {userId}");

            if (booking.Status != BookingStatus.Pending)
                throw new InvalidOperationException($"Cannot create payment for booking with status {booking.Status}");

            if (booking.ExpiresAt < DateTime.UtcNow)
                throw new InvalidOperationException("Booking has expired. Please create a new booking.");

            try
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = booking.TotalAmount,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" },
                    Metadata = new Dictionary<string, string>
                    {
                        { "booking_id", booking.Id.ToString() },
                        { "user_id", userId },
                        { "event_id", booking.EventId.ToString() }
                    },
                    ReceiptEmail = "support@eventbooking.com" // Replace with actual user email
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);

                // Update booking with payment intent ID
                booking.PaymentIntentId = paymentIntent.Id;
                booking.PaymentStatus = paymentIntent.Status;
                await _context.SaveChangesAsync();

                return new PaymentIntentDto
                {
                    ClientSecret = paymentIntent.ClientSecret,
                    PaymentIntentId = paymentIntent.Id,
                    Amount = booking.TotalAmount,
                    Currency = "usd",
                    BookingId = booking.Id.ToString(),
                    Status = paymentIntent.Status
                };
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to create payment intent: {ex.Message}", ex);
            }
        }

        public async Task<PaymentConfirmationDto> ConfirmPayment(string paymentIntentId, string userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.PaymentIntentId == paymentIntentId && b.UserId == userId);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with payment intent {paymentIntentId} not found");

            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.GetAsync(paymentIntentId);

                if (paymentIntent.Status == "succeeded")
                {
                    booking.Status = BookingStatus.Confirmed;
                    booking.PaymentReference = paymentIntentId;
                    booking.PaymentStatus = "succeeded";
                    booking.PaymentConfirmedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();

                    return new PaymentConfirmationDto
                    {
                        BookingId = booking.Id,
                        PaymentIntentId = paymentIntentId,
                        Status = "succeeded",
                        Message = "Payment confirmed successfully",
                        IsSuccessful = true,
                        ConfirmedAt = DateTime.UtcNow
                    };
                }
                else if (paymentIntent.Status == "requires_action")
                {
                    return new PaymentConfirmationDto
                    {
                        BookingId = booking.Id,
                        PaymentIntentId = paymentIntentId,
                        Status = "requires_action",
                        Message = "Additional authentication required",
                        IsSuccessful = false,
                        ConfirmedAt = DateTime.UtcNow
                    };
                }
                else
                {
                    booking.PaymentStatus = paymentIntent.Status;
                    booking.FailureReason = paymentIntent.LastPaymentError?.Message;
                    await _context.SaveChangesAsync();

                    return new PaymentConfirmationDto
                    {
                        BookingId = booking.Id,
                        PaymentIntentId = paymentIntentId,
                        Status = paymentIntent.Status,
                        Message = $"Payment failed: {paymentIntent.LastPaymentError?.Message}",
                        IsSuccessful = false,
                        ConfirmedAt = DateTime.UtcNow
                    };
                }
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to confirm payment: {ex.Message}", ex);
            }
        }

        public async Task<RefundDto> RefundPayment(int bookingId, string userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found");

            if (string.IsNullOrEmpty(booking.PaymentIntentId))
                throw new InvalidOperationException("No payment to refund for this booking");

            if (booking.PaymentStatus != "succeeded")
                throw new InvalidOperationException($"Cannot refund payment with status {booking.PaymentStatus}");

            try
            {
                var service = new RefundService();
                var refundOptions = new RefundCreateOptions
                {
                    PaymentIntent = booking.PaymentIntentId,
                    Metadata = new Dictionary<string, string>
                    {
                        { "booking_id", bookingId.ToString() },
                        { "reason", "booking_cancelled" }
                    }
                };

                var refund = await service.CreateAsync(refundOptions);

                booking.PaymentStatus = "refunded";
                booking.Status = BookingStatus.Cancelled;

                await _context.SaveChangesAsync();

                return new RefundDto
                {
                    BookingId = bookingId,
                    PaymentIntentId = booking.PaymentIntentId,
                    RefundAmount = booking.TotalAmount,
                    Status = refund.Status,
                    Reason = "booking_cancelled",
                    RefundedAt = DateTime.UtcNow
                };
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to process refund: {ex.Message}", ex);
            }
        }

        public async Task<PaymentStatusDto> GetPaymentStatus(string paymentIntentId)
        {
            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.GetAsync(paymentIntentId);

                return new PaymentStatusDto
                {
                    PaymentIntentId = paymentIntent.Id,
                    Status = paymentIntent.Status,
                    Amount = paymentIntent.Amount,
                    Currency = paymentIntent.Currency,
                    CreatedAt = paymentIntent.Created == default ? DateTime.UtcNow : paymentIntent.Created,
                    FailureReason = paymentIntent.LastPaymentError?.Message
                };
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to get payment status: {ex.Message}", ex);
            }
        }

        public Task<bool> ValidateWebhookSignature(string json, string signature)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, signature, _stripeWebhookSecret);
                return Task.FromResult(true);
            }
            catch (StripeException)
            {
                return Task.FromResult(false);
            }
        }

        public async Task ProcessWebhookEvent(string json)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, null, _stripeWebhookSecret, throwOnApiVersionMismatch: false);

                switch (stripeEvent.Type)
                {
                    case "payment_intent.succeeded":
                        await HandlePaymentSucceeded(stripeEvent);
                        break;

                    case "payment_intent.payment_failed":
                        await HandlePaymentFailed(stripeEvent);
                        break;

                    case "charge.refunded":
                        await HandleChargeRefunded(stripeEvent);
                        break;
                }
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to process webhook event: {ex.Message}", ex);
            }
        }

        private async Task HandlePaymentSucceeded(StripeEvent stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null) return;

            var bookingIdStr = paymentIntent.Metadata?.ContainsKey("booking_id") == true 
                ? paymentIntent.Metadata["booking_id"] 
                : null;

            if (!int.TryParse(bookingIdStr, out var bookingId))
                return;

            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return;

            booking.Status = BookingStatus.Confirmed;
            booking.PaymentStatus = "succeeded";
            booking.PaymentConfirmedAt = DateTime.UtcNow;
            booking.PaymentReference = paymentIntent.Id;

            await _context.SaveChangesAsync();
        }

        private async Task HandlePaymentFailed(StripeEvent stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null) return;

            var bookingIdStr = paymentIntent.Metadata?.ContainsKey("booking_id") == true 
                ? paymentIntent.Metadata["booking_id"] 
                : null;

            if (!int.TryParse(bookingIdStr, out var bookingId))
                return;

            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return;

            booking.PaymentStatus = "failed";
            booking.FailureReason = paymentIntent.LastPaymentError?.Message;

            await _context.SaveChangesAsync();
        }

        private async Task HandleChargeRefunded(StripeEvent stripeEvent)
        {
            var charge = stripeEvent.Data.Object as Charge;
            if (charge == null) return;

            var paymentIntentId = charge.PaymentIntentId;
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.PaymentIntentId == paymentIntentId);

            if (booking == null) return;

            booking.PaymentStatus = "refunded";
            booking.Status = BookingStatus.Cancelled;

            await _context.SaveChangesAsync();
        }
    }
}
