namespace EventBooking.Application.DTOs.Payments
{
    public class PaymentIntentDto
    {
        public string ClientSecret { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string Currency { get; set; } = "usd";
        public string BookingId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class PaymentConfirmationDto
    {
        public int BookingId { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsSuccessful { get; set; }
        public DateTime ConfirmedAt { get; set; }
    }

    public class PaymentStatusDto
    {
        public string PaymentIntentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? FailureReason { get; set; }
    }

    public class RefundDto
    {
        public int BookingId { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;
        public long RefundAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime RefundedAt { get; set; }
    }

    public class ProcessPaymentDto
    {
        public int BookingId { get; set; }
        public string PaymentMethodId { get; set; } = string.Empty;
    }

    public class PaymentWebhookDto
    {
        public string Type { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string? FailureReason { get; set; }
    }
}
