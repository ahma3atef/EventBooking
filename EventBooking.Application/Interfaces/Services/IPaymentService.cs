using EventBooking.Application.DTOs.Payments;

namespace EventBooking.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        /// <summary>
        /// Create a payment intent for a booking
        /// </summary>
        Task<PaymentIntentDto> CreatePaymentIntent(int bookingId, string userId);

        /// <summary>
        /// Confirm payment and update booking status
        /// </summary>
        Task<PaymentConfirmationDto> ConfirmPayment(string paymentIntentId, string userId);

        /// <summary>
        /// Process refund for a cancelled booking
        /// </summary>
        Task<RefundDto> RefundPayment(int bookingId, string userId);

        /// <summary>
        /// Get payment status
        /// </summary>
        Task<PaymentStatusDto> GetPaymentStatus(string paymentIntentId);

        /// <summary>
        /// Validate payment webhook from Stripe
        /// </summary>
        Task<bool> ValidateWebhookSignature(string json, string signature);

        /// <summary>
        /// Process webhook event from Stripe
        /// </summary>
        Task ProcessWebhookEvent(string json);
    }
}
