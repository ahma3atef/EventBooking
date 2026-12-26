# Payment Gateway Integration Guide - Stripe

## Overview

This document explains the Stripe payment gateway integration for the Event Booking & Ticketing Platform. It covers setup, implementation, testing, and production deployment.

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Setup Instructions](#setup-instructions)
3. [API Endpoints](#api-endpoints)
4. [Client-Side Implementation](#client-side-implementation)
5. [Webhook Configuration](#webhook-configuration)
6. [Testing Guide](#testing-guide)
7. [Error Handling](#error-handling)
8. [Security Considerations](#security-considerations)
9. [Troubleshooting](#troubleshooting)

---

## Architecture Overview

### Payment Flow Diagram

```
Customer → Event Booking → Payment Intent Created → Stripe Payment Form
														   ↓
													  Payment Processing
														   ↓
						Success Webhook ← Stripe Event ← Payment Result
						   ↓
					  Update Booking Status (Confirmed)
					  Store Payment Reference
					  Send Confirmation Email
```

### Components

1. **StripePaymentService** - Backend payment logic
2. **PaymentsController** - REST API endpoints
3. **Payment DTOs** - Request/response objects
4. **Stripe Webhooks** - Real-time payment events
5. **Database** - Payment metadata storage

### Payment Statuses

- **pending** - Booking created, awaiting payment
- **succeeded** - Payment confirmed successfully
- **failed** - Payment declined
- **refunded** - Payment refunded
- **requires_action** - Additional authentication needed (3D Secure, etc.)

---

## Setup Instructions

### 1. Prerequisites

- Stripe Account (https://stripe.com)
- NuGet Package: Stripe.net

### 2. Install Stripe NuGet Package

```bash
dotnet add package Stripe.net
```

### 3. Get Stripe API Keys

1. Go to https://dashboard.stripe.com/
2. Navigate to Developers → API Keys
3. Copy your keys:
   - **Secret Key** (sk_test_...)
   - **Publishable Key** (pk_test_...)

### 4. Configure appsettings.json

```json
{
  "Stripe": {
	"SecretKey": "sk_test_YOUR_SECRET_KEY",
	"PublishableKey": "pk_test_YOUR_PUBLISHABLE_KEY",
	"WebhookSecret": "whsec_YOUR_WEBHOOK_SECRET"
  }
}
```

### 5. Create Webhook Endpoint

1. Go to Stripe Dashboard → Developers → Webhooks
2. Click "Add Endpoint"
3. Endpoint URL: `https://yourdomain.com/api/payments/webhook`
4. Events to send:
   - `payment_intent.succeeded`
   - `payment_intent.payment_failed`
   - `charge.refunded`
5. Copy Webhook Signing Secret and add to `appsettings.json`

### 6. Update Database

Apply migrations to add payment fields:

```bash
dotnet ef database update
```

---

## API Endpoints

### 1. Create Payment Intent

**Endpoint:** `POST /api/payments/create-intent/{bookingId}`

**Authorization:** Required (Bearer Token)

**Request:**
```http
POST /api/payments/create-intent/5 HTTP/1.1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (Success):**
```json
{
  "success": true,
  "data": {
	"clientSecret": "pi_1Abc123_secret_xyz",
	"paymentIntentId": "pi_1Abc123",
	"amount": 10000,
	"currency": "usd",
	"bookingId": "5",
	"status": "requires_payment_method"
  }
}
```

**Response (Error):**
```json
{
  "success": false,
  "message": "Booking has expired. Please create a new booking."
}
```

**What Happens:**
- Validates booking exists and belongs to user
- Checks booking hasn't expired (30-minute window)
- Creates Stripe PaymentIntent
- Returns `clientSecret` for frontend payment form
- Stores `paymentIntentId` in database

---

### 2. Confirm Payment

**Endpoint:** `POST /api/payments/confirm`

**Authorization:** Required (Bearer Token)

**Request:**
```json
{
  "paymentIntentId": "pi_1Abc123"
}
```

**Response (Success):**
```json
{
  "success": true,
  "data": {
	"bookingId": 5,
	"paymentIntentId": "pi_1Abc123",
	"status": "succeeded",
	"message": "Payment confirmed successfully",
	"isSuccessful": true,
	"confirmedAt": "2026-01-15T10:30:00Z"
  }
}
```

**What Happens:**
- Retrieves PaymentIntent from Stripe
- Checks payment status
- If succeeded:
  - Updates booking status to `Confirmed`
  - Stores payment reference (charge ID)
  - Saves payment confirmation time
- Returns success/failure status

---

### 3. Process Refund

**Endpoint:** `POST /api/payments/refund/{bookingId}`

**Authorization:** Required (Bearer Token)

**Request:**
```http
POST /api/payments/refund/5 HTTP/1.1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (Success):**
```json
{
  "success": true,
  "data": {
	"bookingId": 5,
	"paymentIntentId": "pi_1Abc123",
	"refundAmount": 10000,
	"status": "succeeded",
	"reason": "booking_cancelled",
	"refundedAt": "2026-01-15T11:00:00Z"
  }
}
```

**What Happens:**
- Validates booking exists and payment was successful
- Creates Stripe Refund
- Updates booking status to `Cancelled`
- Saves refund timestamp
- Marks payment as `refunded`

---

### 4. Get Payment Status

**Endpoint:** `GET /api/payments/status/{paymentIntentId}`

**Authorization:** Required (Bearer Token)

**Request:**
```http
GET /api/payments/status/pi_1Abc123 HTTP/1.1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response:**
```json
{
  "success": true,
  "data": {
	"paymentIntentId": "pi_1Abc123",
	"status": "succeeded",
	"amount": 10000,
	"currency": "usd",
	"createdAt": "2026-01-15T10:00:00Z",
	"failureReason": null
  }
}
```

---

### 5. Webhook Endpoint

**Endpoint:** `POST /api/payments/webhook`

**Authorization:** None (uses Stripe signature validation)

**Stripe Events Handled:**

#### Event: `payment_intent.succeeded`
```json
{
  "type": "payment_intent.succeeded",
  "data": {
	"object": {
	  "id": "pi_1Abc123",
	  "status": "succeeded",
	  "amount": 10000,
	  "metadata": {
		"booking_id": "5",
		"user_id": "user123",
		"event_id": "1"
	  }
	}
  }
}
```

**Action:**
- Updates booking to `Confirmed`
- Sets payment status to `succeeded`
- Stores charge ID as payment reference
- Records payment confirmation time

#### Event: `payment_intent.payment_failed`
```json
{
  "type": "payment_intent.payment_failed",
  "data": {
	"object": {
	  "id": "pi_1Abc123",
	  "status": "requires_payment_method",
	  "last_payment_error": {
		"message": "Your card was declined"
	  }
	}
  }
}
```

**Action:**
- Sets payment status to `failed`
- Stores failure reason
- Keeps booking in `Pending` status
- Allows user to retry with different payment method

#### Event: `charge.refunded`
```json
{
  "type": "charge.refunded",
  "data": {
	"object": {
	  "id": "ch_1Abc123",
	  "payment_intent": "pi_1Abc123",
	  "refunded": true
	}
  }
}
```

**Action:**
- Sets payment status to `refunded`
- Updates booking status to `Cancelled`
- Triggers refund notification

---

## Client-Side Implementation

### Frontend Payment Flow (React Example)

```javascript
import { loadStripe } from '@stripe/js';
import { CardElement, Elements, useStripe, useElements } from '@stripe/react-stripe-js';

const stripePromise = loadStripe(process.env.REACT_APP_STRIPE_PUBLISHABLE_KEY);

function PaymentForm({ bookingId, token }) {
  const stripe = useStripe();
  const elements = useElements();
  const [paymentIntentId, setPaymentIntentId] = useState('');
  const [clientSecret, setClientSecret] = useState('');
  const [loading, setLoading] = useState(false);

  // Step 1: Create Payment Intent
  const handleCreateIntent = async () => {
	setLoading(true);
	try {
	  const response = await fetch(
		`/api/payments/create-intent/${bookingId}`,
		{
		  method: 'POST',
		  headers: {
			'Authorization': `Bearer ${token}`,
			'Content-Type': 'application/json'
		  }
		}
	  );

	  const result = await response.json();
	  if (result.success) {
		setPaymentIntentId(result.data.paymentIntentId);
		setClientSecret(result.data.clientSecret);
	  } else {
		alert('Error: ' + result.message);
	  }
	} catch (error) {
	  console.error('Error creating intent:', error);
	} finally {
	  setLoading(false);
	}
  };

  // Step 2: Confirm Payment
  const handleConfirmPayment = async () => {
	setLoading(true);
	try {
	  // Use Stripe SDK to confirm payment
	  const { paymentIntent, error } = await stripe.confirmCardPayment(
		clientSecret,
		{
		  payment_method: {
			card: elements.getElement(CardElement),
			billing_details: { name: 'Customer Name' }
		  }
		}
	  );

	  if (error) {
		alert('Payment failed: ' + error.message);
		return;
	  }

	  // Confirm with backend
	  const response = await fetch('/api/payments/confirm', {
		method: 'POST',
		headers: {
		  'Authorization': `Bearer ${token}`,
		  'Content-Type': 'application/json'
		},
		body: JSON.stringify({
		  paymentIntentId: paymentIntentId
		})
	  });

	  const result = await response.json();
	  if (result.success && result.data.isSuccessful) {
		alert('Payment successful!');
		// Redirect to booking confirmation
	  } else {
		alert('Payment confirmation failed');
	  }
	} catch (error) {
	  console.error('Error confirming payment:', error);
	} finally {
	  setLoading(false);
	}
  };

  return (
	<div>
	  <h3>Complete Your Payment</h3>

	  {!clientSecret ? (
		<button onClick={handleCreateIntent} disabled={loading}>
		  {loading ? 'Creating...' : 'Start Payment'}
		</button>
	  ) : (
		<>
		  <CardElement />
		  <button onClick={handleConfirmPayment} disabled={loading}>
			{loading ? 'Processing...' : 'Confirm Payment'}
		  </button>
		</>
	  )}
	</div>
  );
}

export default function Payment() {
  return (
	<Elements stripe={stripePromise}>
	  <PaymentForm bookingId={5} token={localStorage.getItem('token')} />
	</Elements>
  );
}
```

---

## Webhook Configuration

### Securing Webhooks

Stripe webhooks are signed using HMAC-SHA256. The signature is included in the `Stripe-Signature` header.

**Example Header:**
```
Stripe-Signature: t=1326853478,v1=6ffbb59b9c7ef1025c33586696f1db61470154392c65d8923f6fbcc92ab4f54e
```

### Webhook Processing Flow

1. **Receive Request**
   - Extract JSON body
   - Extract `Stripe-Signature` header

2. **Validate Signature**
   - Reconstruct signed content: `{timestamp}.{json}`
   - Create HMAC using webhook secret
   - Compare with signature

3. **Process Event**
   - Identify event type
   - Extract relevant data (PaymentIntent, Charge, etc.)
   - Update database
   - Return 200 OK

### Webhook Deployment Checklist

- [ ] Generate webhook secret in Stripe Dashboard
- [ ] Add webhook secret to `appsettings.json`
- [ ] Deploy code with webhook endpoint
- [ ] Configure webhook URL in Stripe Dashboard
- [ ] Add events to webhook subscription
- [ ] Test with Stripe CLI

### Local Testing with Stripe CLI

```bash
# Install Stripe CLI
# https://stripe.com/docs/stripe-cli

# Login to your Stripe account
stripe login

# Forward webhooks to local endpoint
stripe listen --forward-to localhost:5000/api/payments/webhook

# Trigger test events
stripe trigger payment_intent.succeeded
```

---

## Testing Guide

### Test Card Numbers

| Card Number | Scenario | CVC | Date |
|------------|----------|-----|------|
| 4242 4242 4242 4242 | Successful payment | Any 3 digits | Future date |
| 4000 0000 0000 0002 | Decline | Any 3 digits | Future date |
| 4000 0025 0000 3155 | Decline (incorrect CVC) | 999 | Future date |
| 4000 0000 0000 0069 | Requires 3D Secure | Any 3 digits | Future date |
| 3782 822463 10005 | American Express | 1234 | Future date |

### Test Flow

1. **Create Booking**
   ```
   POST /api/bookings
   {
	 "eventId": 1,
	 "tickets": [
	   { "ticketTypeId": 1, "quantity": 2 }
	 ]
   }
   ```

2. **Create Payment Intent**
   ```
   POST /api/payments/create-intent/5
   ```
   - Receives `clientSecret`

3. **Process Payment (Frontend)**
   - Load Stripe payment form
   - Enter test card: 4242 4242 4242 4242
   - Confirm payment in browser

4. **Confirm Payment**
   ```
   POST /api/payments/confirm
   {
	 "paymentIntentId": "pi_1Abc123"
   }
   ```

5. **Verify**
   - Check booking status is `Confirmed`
   - Verify payment reference stored
   - Confirm payment confirmation time recorded

---

## Error Handling

### Common Errors

#### Invalid Booking
```json
{
  "success": false,
  "message": "Booking with ID 999 not found for user user123"
}
```

#### Expired Booking
```json
{
  "success": false,
  "message": "Booking has expired. Please create a new booking."
}
```

#### Invalid Payment Status
```json
{
  "success": false,
  "message": "Cannot create payment for booking with status Cancelled"
}
```

#### Stripe API Error
```json
{
  "success": false,
  "message": "Failed to create payment intent: Your API key is invalid"
}
```

### Error Recovery

**Payment Failed:**
1. User retries with different card
2. System creates new PaymentIntent
3. User can try again within 30 minutes

**Webhook Delivery Failed:**
1. Stripe retries for 24 hours
2. Manual intervention may be needed
3. Check logs: Stripe Dashboard → Developers → Webhooks

---

## Security Considerations

### 1. API Key Security

**DO:**
- Store secrets in environment variables
- Use different keys for dev/staging/production
- Rotate keys periodically
- Use restrictive IAM policies

**DON'T:**
- Hardcode keys in source code
- Share keys in emails/chat
- Commit keys to version control
- Use same key for all environments

### 2. PCI Compliance

**We DO:**
- Never handle raw card data (Stripe handles it)
- Use Stripe SDK for payment processing
- Transmit data over HTTPS only
- Validate webhook signatures

**We DON'T:**
- Store card numbers
- Send card data to our servers
- Handle payment data directly

### 3. HTTPS Requirement

```csharp
// Enforce HTTPS in production
if (!app.Environment.IsDevelopment())
{
	app.UseHsts();
	app.UseHttpsRedirection();
}
```

### 4. Webhook Signature Validation

```csharp
// Always validate before processing
var isValid = await _paymentService.ValidateWebhookSignature(json, signature);
if (!isValid)
	return Unauthorized("Invalid signature");
```

### 5. Rate Limiting

```csharp
// Limit payment intent creation per user
// Implement in controller or middleware
var recentIntents = await _context.Bookings
	.Where(b => b.UserId == userId && 
		   EF.Functions.DateDiffMinute(b.BookingDate, DateTime.UtcNow) < 1)
	.CountAsync();

if (recentIntents > 5)
	return TooManyRequests("Too many payment attempts");
```

---

## Troubleshooting

### Issue: "No such payment intent"

**Cause:** Invalid or mismatched PaymentIntent ID

**Solution:**
```csharp
// Log the ID being used
_logger.LogInformation($"Looking up PaymentIntent: {paymentIntentId}");
```

### Issue: "Invalid Signature"

**Cause:** Wrong webhook secret or corrupted payload

**Solution:**
```bash
# Verify webhook secret in appsettings.json
# Match exactly with Stripe Dashboard
stripe listen --print-secret
```

### Issue: "Booking not found"

**Cause:** User ID not properly extracted from token

**Solution:**
```csharp
// Debug claim extraction
var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
_logger.LogWarning($"User ID from claims: {userId}");
```

### Issue: Webhook not receiving events

**Cause:** Endpoint not registered or events not selected

**Solution:**
1. Verify URL in Stripe Dashboard
2. Check firewall/proxy allowing webhook traffic
3. Confirm events selected in webhook configuration
4. Test with `stripe trigger` command

### Issue: Payment succeeded but booking not updated

**Cause:** Webhook not processed or delayed

**Solution:**
```csharp
// Add logging to webhook handler
_logger.LogInformation($"Processing webhook: {@event.Type}");

// Check webhook logs in Stripe Dashboard
// Resend webhook if needed
```

---

## Production Checklist

- [ ] Use live Stripe keys (sk_live_..., pk_live_...)
- [ ] Update webhook URL to production domain
- [ ] Enable HTTPS everywhere
- [ ] Set strong password policies
- [ ] Enable 2FA on Stripe account
- [ ] Review and test error handling
- [ ] Set up monitoring/alerts
- [ ] Configure email notifications
- [ ] Test refund process
- [ ] Document runbook for incidents
- [ ] Set up logging aggregation (ELK, Splunk)
- [ ] Enable audit logging
- [ ] Conduct security review
- [ ] Get PCI compliance attestation if needed

---

## References

- [Stripe Documentation](https://stripe.com/docs)
- [Payment Intents API](https://stripe.com/docs/payments/payment-intents)
- [Webhook Events](https://stripe.com/docs/api/events)
- [Stripe.NET Library](https://github.com/stripe/stripe-dotnet)
- [PCI DSS Compliance](https://stripe.com/docs/security/pci-compliance)

---

**Last Updated:** January 2026
**Version:** 1.0
**Status:** Production Ready
