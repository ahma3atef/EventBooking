# Event Booking Platform - Quick Reference Guide

## 🎯 Business Model at a Glance

```
ADMIN
 ├─ Manage Categories
 ├─ Manage ALL Events
 ├─ View ALL Bookings
 └─ System Configuration

ORGANIZER
 ├─ Create Events
 ├─ Define Ticket Types
 ├─ View Own Event Bookings
 └─ Publish/Unpublish Events

CUSTOMER
 ├─ Browse Events
 ├─ Make Bookings
 ├─ View Own Bookings
 └─ Complete Payment
```

## 📊 Data Flow Diagram

```
Customer → Browse Events → Select Tickets → Create Booking (Pending)
													↓
										   30-min Expiration Timer
													↓
							  ┌─────────────────────┴─────────────────────┐
							  ↓                                           ↓
						Pay for Booking                            Time Expires
						(Confirm Booking)                        (Auto-released)
							  ↓                                           ↓
						Status: Confirmed                    Booking Expires
						Issue Tickets                      Tickets Available Again
							  ↓
						Customer Receives
						Ticket Codes (QR/Barcode)
							  ↓
						Attend Event
							  ↓
						Check-in with Ticket
```

## 🔄 Booking State Machine

```
		 Create
		  │
		  ▼
	   PENDING (30 min timeout)
	   /            \
	  ▼              ▼
   CONFIRM         AUTO-EXPIRE
	 │                 │
	 ▼                 ▼
  CONFIRMED        AVAILABLE
				   (tickets returned)

  CANCEL from PENDING or CONFIRMED
	 │
	 ▼
  CANCELLED (tickets returned)
```

## 🗄️ Database Tables Overview

| Table | Purpose | Key Fields |
|-------|---------|-----------|
| **AspNetUsers** | User accounts | Id, Email, PasswordHash |
| **Category** | Event categories | Id, Name, Description |
| **Event** | Events to book | Id, Title, StartDate, OrganizerId, Status |
| **TicketType** | Pricing tiers | Id, Name, Price, TotalQuantity, AvailableQuantity |
| **Booking** | Customer reservations | Id, UserId, EventId, TotalAmount, Status, ExpiresAt |
| **Ticket** | Individual tickets | Id, BookingId, TicketTypeId, TicketCode, PriceAtBooking |

## 🔐 Authentication Flow

```
1. User submits email + password
   ↓
2. Server validates credentials
   ↓
3. Generate JWT Token with:
   - User ID
   - Email
   - Role (Admin/Organizer/Customer)
   - Expiration (24 hours)
   ↓
4. Return token to client
   ↓
5. Client stores token (localStorage)
   ↓
6. Client sends with every request:
   Authorization: Bearer <token>
   ↓
7. Server validates token signature
   ↓
8. Extract claims (user info)
   ↓
9. Check role for authorization
```

## 🛡️ Authorization Matrix

```
Endpoint                     | Public | Customer | Organizer | Admin
------------------------------|--------|----------|-----------|-------
GET /events                   |   ✓    |    ✓     |     ✓     |   ✓
POST /events                  |   ✗    |    ✗     |     ✓     |   ✓
PUT /events/own               |   ✗    |    ✗     |     ✓     |   ✓
PUT /events/any               |   ✗    |    ✗     |     ✗     |   ✓
DELETE /events                |   ✗    |    ✗     |     ✓     |   ✓
POST /bookings                |   ✗    |    ✓     |     ✓     |   ✓
GET /bookings/own             |   ✗    |    ✓     |     ✓     |   ✓
GET /bookings/all             |   ✗    |    ✗     |     ✗     |   ✓
POST /categories              |   ✗    |    ✗     |     ✗     |   ✓
```

## 💾 Key Business Logic

### Ticket Quantity Management
```
TicketType.TotalQuantity = 100          (never changes)
TicketType.AvailableQuantity = 100      (initially)

Customer books 20 tickets:
AvailableQuantity = 80

Customer books 15 more:
AvailableQuantity = 65

Customer cancels their first booking (20 tickets):
AvailableQuantity = 85

Result: 85 available, 15 booked (confirmed) = 100 total ✓
```

### Booking Expiration
```
Booking Created: 10:00 AM
Expires At: 10:30 AM (30 minutes later)

10:15 AM → Pending, Time left: 15 mins
10:29 AM → Pending, Time left: 1 min
10:31 AM → Expired, Tickets auto-released
Customer must re-book
```

### Price History
```
When Created:
TicketType.Price = $50

When Customer Books:
Ticket.PriceAtBooking = $50 (stored)

If Price Changes Later:
TicketType.Price = $60 (new bookings)
Previous Ticket.PriceAtBooking = $50 (unchanged)

Benefits:
- Invoice accuracy
- No price disputes
- Historical reporting
```

## 🧮 Concurrency Control

```
Problem: Two customers buy last ticket simultaneously

Without RowVersion:
Customer 1: Available = 1, Update: Available = 0
Customer 2: Available = 1, Update: Available = 0
Result: OVERSOLD ❌

With RowVersion:
Customer 1: Read RowVersion = 5
		   Update WHERE RowVersion = 5
		   SET RowVersion = 6
		   SUCCESS ✓

Customer 2: Read RowVersion = 5 (old)
		   Update WHERE RowVersion = 5
		   SET RowVersion = 6
		   FAIL! (RowVersion now 6)

Customer 2 retries:
		   See correct available count
		   Maybe sells out or succeeds with retry
```

## 🏗️ Layered Architecture

```
API LAYER (HttpRequest → HttpResponse)
│
├─ Controllers (AuthController, EventsController, etc.)
├─ Middlewares (GlobalExceptionMiddleware)
└─ Models (DTOs)

APPLICATION LAYER (Business Rules)
│
├─ Services (EventService, BookingService, etc.)
├─ Interfaces (IEventService, IBookingService, etc.)
└─ DTOs (CreateEventDto, BookingDto, etc.)

DOMAIN LAYER (Core Logic)
│
├─ Entities (Event, Booking, Ticket, etc.)
├─ Enums (EventStatus, BookingStatus)
└─ Base Classes (BaseEntity)

INFRASTRUCTURE LAYER (Data Access)
│
├─ Repositories (GenericRepository, UnitOfWork)
├─ DbContext (AppDbContext)
└─ Configurations (Entity mappings)

DATABASE LAYER (SQL Server)
│
└─ Tables (Events, Bookings, Tickets, etc.)
```

## 🔧 Key Patterns

| Pattern | Purpose | Location |
|---------|---------|----------|
| **Repository** | Abstract data access | GenericRepository.cs |
| **UnitOfWork** | Coordinate transactions | UnitOfWork.cs |
| **Dependency Injection** | Loose coupling | Program.cs |
| **DTO** | Data transfer security | DTOs/* |
| **Service Layer** | Encapsulate business logic | Services/* |
| **Middleware** | Cross-cutting concerns | GlobalExceptionMiddleware |

## 📋 Common Operations

### Register & Login
```
POST /api/auth/register → Get user account
POST /api/auth/login → Get JWT token
Add token to future requests: Authorization: Bearer <token>
```

### Browse Events
```
GET /api/events?pageNumber=1&pageSize=10
→ See paginated event list with ticket availability
```

### Create Booking
```
POST /api/bookings
{
	"eventId": 1,
	"tickets": [
		{ "ticketTypeId": 1, "quantity": 2 },
		{ "ticketTypeId": 2, "quantity": 1 }
	]
}
→ Booking created, 30-min timer starts
```

### Confirm Booking
```
PUT /api/bookings/{id}/confirm
{ "paymentReference": "PAY-12345" }
→ Payment recorded, status = Confirmed
```

### Cancel Booking
```
PUT /api/bookings/{id}/cancel
→ Status = Cancelled, tickets returned to inventory
```

## 🚀 Deployment Checklist

- [ ] Database connection string configured
- [ ] JWT secret key configured securely
- [ ] CORS policy configured for frontend
- [ ] Database migrations applied
- [ ] Admin account created
- [ ] SSL/HTTPS enabled
- [ ] Logging configured
- [ ] Error handling tested
- [ ] Load testing completed
- [ ] Security audit performed

## 📞 Support & Troubleshooting

**Issue: "Unauthorized" on every request**
→ Check JWT token: `Authorization: Bearer <token>`
→ Token might be expired (24-hour validity)
→ Login again to get fresh token

**Issue: "Insufficient tickets"**
→ Check AvailableQuantity > quantity requested
→ Another user might have just booked
→ Refresh and try again

**Issue: "Booking expired"**
→ 30-minute timer ran out
→ Create new booking (re-book tickets)
→ This time complete payment within 30 mins

**Issue: "Access Denied"**
→ Check user role vs required role
→ Admin can access everything
→ Organizer can only manage own events
→ Customer can only see own bookings

---

**Last Updated:** January 2025  
**Version:** 1.0
