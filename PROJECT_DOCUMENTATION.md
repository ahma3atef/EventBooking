# Event Booking & Ticketing Platform - Complete Technical & Business Documentation

## Table of Contents
1. [Business Overview](#business-overview)
2. [Architecture Overview](#architecture-overview)
3. [Project Structure](#project-structure)
4. [Domain Layer](#domain-layer)
5. [Application Layer](#application-layer)
6. [Infrastructure Layer](#infrastructure-layer)
7. [API Layer](#api-layer)
8. [Authentication & Authorization](#authentication--authorization)
9. [Database Design](#database-design)
10. [Business Logic & Workflows](#business-logic--workflows)
11. [Design Patterns Used](#design-patterns-used)
12. [API Endpoints Documentation](#api-endpoints-documentation)

---

## Business Overview

### 🎯 Project Purpose
An **Event Booking & Ticketing Platform** that allows:
- **Event Organizers** to create and manage events with multiple ticket types
- **Administrators** to oversee the platform and manage content
- **Customers** to browse, search, and book tickets for events

### 💼 Key Business Features

| Feature | Benefit | User Role |
|---------|---------|-----------|
| **Event Creation** | Organizers can quickly publish events | Organizer, Admin |
| **Dynamic Ticket Pricing** | Different ticket tiers (VIP, Regular, Early Bird) | Organizer |
| **Secure Bookings** | Customers can reserve tickets with confirmation | Customer |
| **Inventory Management** | Automatic tracking of available tickets | System |
| **Payment Integration Ready** | Secure payment reference tracking | All |
| **User Authentication** | Secure role-based access control | All |
| **Event Discovery** | Search and filter events by category | Customer |

### 👥 User Roles

```
┌─────────────────────────────────────────────────────────────┐
│                        USER ROLES                           │
├─────────────────────────────────────────────────────────────┤
│ 1. ADMIN                                                     │
│    • Full platform access                                   │
│    • Manage categories, events, users                       │
│    • View all bookings and analytics                        │
│    • System configuration                                   │
│                                                             │
│ 2. ORGANIZER                                                │
│    • Create and manage own events                           │
│    • Define ticket types and pricing                        │
│    • View bookings for their events                         │
│    • Event performance tracking                             │
│                                                             │
│ 3. CUSTOMER                                                 │
│    • Browse and search public events                        │
│    • Make ticket bookings                                   │
│    • View own booking history                               │
│    • Complete payment for bookings                          │
└─────────────────────────────────────────────────────────────┘
```

---

## Architecture Overview

### 🏗️ Layered Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                   PRESENTATION LAYER                     │
│              (REST API - Controllers)                    │
│  - Handles HTTP requests/responses                       │
│  - Input validation                                      │
│  - Route mapping                                         │
└──────────────────────┬──────────────────────────────────┘
					   │
┌──────────────────────▼──────────────────────────────────┐
│               APPLICATION LAYER                         │
│    (Business Logic - Services & DTOs)                   │
│  - Service interfaces                                   │
│  - Data transfer objects                                │
│  - Business rules implementation                        │
│  - Use case orchestration                               │
└──────────────────────┬──────────────────────────────────┘
					   │
┌──────────────────────▼──────────────────────────────────┐
│                 DOMAIN LAYER                            │
│         (Entities & Core Business Rules)                │
│  - Domain entities (Event, Booking, etc.)               │
│  - Enums and value objects                              │
│  - Business constraints                                 │
└──────────────────────┬──────────────────────────────────┘
					   │
┌──────────────────────▼──────────────────────────────────┐
│            INFRASTRUCTURE LAYER                         │
│    (Data Access & External Services)                    │
│  - Repository implementations                           │
│  - Database context (EF Core)                           │
│  - Service implementations                              │
│  - Migrations                                           │
└──────────────────────┬──────────────────────────────────┘
					   │
┌──────────────────────▼──────────────────────────────────┐
│          DATABASE LAYER                                 │
│       (SQL Server Data Persistence)                     │
└─────────────────────────────────────────────────────────┘
```

### 🎯 Architecture Benefits

1. **Separation of Concerns** - Each layer has a single responsibility
2. **Testability** - Easy to unit test services and business logic
3. **Maintainability** - Changes in one layer don't affect others
4. **Reusability** - Services can be reused across different controllers
5. **Scalability** - Easy to add new features without breaking existing code

---

## Project Structure

```
EventBooking/
│
├── EventBooking.API/                          [PRESENTATION LAYER]
│   ├── Controllers/
│   │   ├── AuthController.cs                 (User authentication)
│   │   ├── CategoriesController.cs          (Category management)
│   │   ├── EventsController.cs              (Event management)
│   │   ├── TicketTypesController.cs         (Ticket type management)
│   │   └── BookingsController.cs            (Booking management)
│   ├── Middlewares/
│   │   └── GlobalExceptionMiddleware.cs     (Error handling)
│   ├── Services/
│   │   └── CurrentUserService.cs            (Get logged-in user info)
│   ├── Program.cs                           (Dependency injection setup)
│   ├── appsettings.json                     (Configuration)
│   └── EventBooking.API.http                (API testing file)
│
├── EventBooking.Application/                 [APPLICATION LAYER]
│   ├── Interfaces/
│   │   ├── Repositories/
│   │   │   └── IGenericRepository.cs        (Generic CRUD interface)
│   │   └── Services/
│   │       ├── IAuthService.cs              (Auth contracts)
│   │       ├── ICategoryService.cs          (Category contracts)
│   │       ├── IEventService.cs             (Event contracts)
│   │       ├── ITicketTypeService.cs        (Ticket type contracts)
│   │       ├── IBookingService.cs           (Booking contracts)
│   │       └── ICurrentUserService.cs       (User context)
│   ├── DTOs/                                (Data Transfer Objects)
│   │   ├── Auth/                            (Authentication DTOs)
│   │   ├── Categories/                      (Category DTOs)
│   │   ├── Events/                          (Event DTOs)
│   │   ├── Tickets/                         (Ticket DTOs)
│   │   └── Bookings/                        (Booking DTOs)
│   ├── Common/
│   │   ├── ApiResponse.cs                   (Standard API response)
│   │   ├── AppRoles.cs                      (Role constants)
│   │   └── PagedResult.cs                   (Pagination)
│   └── Helper/                              (Utility functions)
│
├── EventBooking.Domain/                      [DOMAIN LAYER]
│   ├── Entities/
│   │   ├── ApplicationUser.cs               (User entity)
│   │   ├── Event.cs                         (Event entity)
│   │   ├── Category.cs                      (Category entity)
│   │   ├── TicketType.cs                    (Ticket type entity)
│   │   ├── Booking.cs                       (Booking entity)
│   │   └── Ticket.cs                        (Individual ticket)
│   ├── Enums/
│   │   └── AppEnums.cs                      (EventStatus, BookingStatus)
│   └── Common/
│       └── BaseEntity.cs                    (Base class for entities)
│
└── EventBooking.Infrastructure/              [INFRASTRUCTURE LAYER]
	├── Data/
	│   ├── AppDbContext.cs                  (EF Core DbContext)
	│   ├── DbSeeder.cs                      (Database initialization)
	│   ├── Configurations/                  (Entity configurations)
	│   └── Migrations/                      (Database migrations)
	├── Repositories/
	│   ├── GenericRepository.cs             (Generic CRUD operations)
	│   ├── UnitOfWork.cs                    (Transaction management)
	│   └── BookingRepository.cs             (Booking-specific queries)
	└── Services/
		├── AuthService.cs                   (Authentication logic)
		├── CategoryService.cs               (Category logic)
		├── EventService.cs                  (Event logic)
		├── TicketTypeService.cs             (Ticket type logic)
		└── BookingService.cs                (Booking logic)
```

---

## Domain Layer

The Domain Layer contains the **core business entities** and rules.

### Core Entities Relationships

```
ApplicationUser
│
├─► Event (1-to-Many)
│   │
│   ├─► Category (Many-to-1)
│   │
│   ├─► TicketType (1-to-Many)
│   │   │
│   │   └─► Ticket (1-to-Many)
│   │
│   └─► Booking (1-to-Many)
│       │
│       ├─► Ticket (1-to-Many)
│       │
│       └─► ApplicationUser (Many-to-1)
```

### 1️⃣ ApplicationUser Entity

**Purpose**: Represents a user in the system

```csharp
ApplicationUser : IdentityUser
{
	// Built-in properties from IdentityUser
	- Id                   // Unique identifier
	- Email                // Email address
	- UserName             // Username
	- PasswordHash         // Hashed password

	// Custom properties
	- CreatedAt            // Registration date
	- UpdatedAt            // Last update date

	// Relationships
	- Events               // Events created by user (Organizer)
	- Bookings             // Bookings made by user (Customer)
}
```

**Business Logic**:
- Uses **ASP.NET Identity** for security
- Password hashing is automatic
- Each user can be Admin, Organizer, or Customer
- Soft delete not applied (users are permanent records)

---

### 2️⃣ Category Entity

**Purpose**: Classifies events (Music, Sports, Technology, etc.)

```csharp
Category : BaseEntity<int>
{
	- Id                   // Primary key
	- Name                 // Category name (required)
	- Description          // Category description (optional)
	- CreatedAt            // When created
	- UpdatedAt            // When updated
	- IsDeleted            // Soft delete flag

	// Relationships
	- Events               // All events in this category
}
```

**Business Logic**:
- Categories are created by **Admins only**
- Used for filtering events
- Multiple events can share a category
- Soft deleted categories hide their events

---

### 3️⃣ Event Entity

**Purpose**: The main entity - represents an event to book tickets for

```csharp
Event : BaseEntity<int>
{
	- Id                   // Primary key
	- Title                // Event name (required)
	- Description          // Event details
	- StartDate            // When event starts
	- EndDate              // When event ends
	- VenueName            // Location name
	- Address              // Full address
	- ImageUrl             // Event image URL
	- Status               // Draft, Published, Cancelled, etc.
	- CategoryId           // Which category (FK)
	- OrganizerId          // Who created it (FK)
	- CreatedAt            // When created
	- UpdatedAt            // When updated
	- IsDeleted            // Soft delete flag

	// Relationships
	- Category             // Category reference
	- Organizer            // User who created event
	- TicketTypes          // Available ticket types
	- Bookings             // All bookings for this event
}
```

**Business Logic**:
- **Only Organizers and Admins** can create events
- Organizers can only edit/delete their own events
- Admins can edit/delete any event
- Events must have at least one ticket type
- Events are **soft deleted** (can be recovered)

---

### 4️⃣ TicketType Entity

**Purpose**: Different pricing tiers for the same event

```csharp
TicketType : BaseEntity<int>
{
	- Id                   // Primary key
	- Name                 // VIP, Regular, Early Bird, etc.
	- Price                // Decimal price (e.g., 50.99)
	- TotalQuantity        // Total tickets available
	- AvailableQuantity    // Currently unsold tickets
	- RowVersion           // For concurrency control
	- EventId              // Which event (FK)
	- CreatedAt            // When created
	- UpdatedAt            // When updated
	- IsDeleted            // Soft delete flag

	// Relationships
	- Event                // The event it belongs to
	- Tickets              // Individual tickets sold
}
```

**Business Logic**:
- Multiple ticket types per event (VIP=$100, Regular=$50)
- `AvailableQuantity` decreases when booked
- Restored when booking is cancelled
- **RowVersion** prevents overselling (concurrency control)
- Only event organizer can modify

---

### 5️⃣ Booking Entity

**Purpose**: Represents a customer's ticket purchase reservation

```csharp
Booking : BaseEntity<int>
{
	- Id                   // Primary key
	- BookingDate          // When booking was created
	- ExpiresAt            // Expiration time (30 mins for pending)
	- TotalAmount          // Total cost
	- Status               // Pending, Confirmed, Cancelled
	- PaymentReference     // Payment transaction ID
	- UserId               // Customer (FK)
	- EventId              // Which event (FK)
	- CreatedAt            // When created
	- UpdatedAt            // When updated
	- IsDeleted            // Soft delete flag

	// Relationships
	- User                 // Customer who booked
	- Event                // Event being booked
	- Tickets              // Individual tickets in booking
}
```

**Business Logic**:
- **Status Flow**: Pending → Confirmed → (or) Cancelled
- Pending bookings expire after **30 minutes**
- Requires payment confirmation to become Confirmed
- Cancellation refunds tickets back to inventory
- Customers can only view/cancel their own bookings
- Admins can view all bookings

---

### 6️⃣ Ticket Entity

**Purpose**: Individual ticket in a booking

```csharp
Ticket : BaseEntity<int>
{
	- Id                   // Primary key
	- AttendeeName         // Who will attend
	- TicketCode           // Unique barcode/QR code
	- PriceAtBooking       // Price when booked (historical)
	- IsCheckedIn          // Has ticket been used?
	- CheckedInAt          // When scanned at event
	- BookingId            // Which booking (FK)
	- TicketTypeId         // Which type (FK)
	- CreatedAt            // When created
	- UpdatedAt            // When updated
	- IsDeleted            // Soft delete flag

	// Relationships
	- Booking              // Parent booking
	- TicketType           // Ticket category
}
```

**Business Logic**:
- Generated automatically when booking is created
- 1 Booking can have multiple Tickets (buy 3 tickets = 3 Ticket records)
- Each ticket has unique TicketCode (barcode/QR)
- Check-in tracking for event admission
- Price is stored (even if ticket type price changes later)

### 📊 Enums

```csharp
// EventStatus
enum EventStatus
{
	Draft       // Not yet published
	Published   // Available for booking
	Cancelled   // No longer accepting bookings
	Completed   // Event has finished
}

// BookingStatus
enum BookingStatus
{
	Pending     // Awaiting payment (expires in 30 mins)
	Confirmed   // Payment received, tickets issued
	Cancelled   // Booking cancelled, refund processed
}
```


---

## Application Layer

The Application Layer contains **business logic, DTOs, and service contracts**.

### Service Interfaces

Each service has a contract (interface) that defines operations available.

#### IAuthService - Authentication & Authorization

Handles user registration and login with JWT tokens.

Operations:
- Register: Create new user account
- Login: Verify credentials, return JWT token
- GetCurrentUser: Retrieve logged-in user profile

Returns JWT token (24-hour validity) with User ID, Email, Role

#### IEventService - Core Event Management

Manages event lifecycle from creation to deletion.

Operations:
- GetPublicEvents: List with pagination and filtering
- GetById: Get event details with ticket types
- GetOrganizerEvents: Get user's own events
- CreateEvent: Create new event (Organizer/Admin)
- UpdateEvent: Update event (Organizer owns or Admin)
- Delete: Soft delete event

Validation:
- Event dates must be valid
- Category must exist
- Only organizers can create
- Soft deletion hides from queries

#### ITicketTypeService - Ticket Management

Manages different ticket pricing tiers.

Operations:
- GetByEventId: Get available ticket types
- Create: Add new ticket type
- Update: Modify pricing/quantity
- Delete: Soft delete ticket type

Business Rules:
- Track AvailableQuantity (decreases with bookings)
- Price stored at booking time (historical record)
- Multiple types per event (VIP, Regular, Early Bird)
- Concurrency control via RowVersion

#### IBookingService - Ticket Booking (NEW)

Complete booking lifecycle management.

Operations:
- CreateBooking: Create booking with multiple tickets
- GetById: Get booking details
- GetUserBookings: Get customer bookings
- GetEventBookings: Get all bookings for event (Admin)
- ConfirmBooking: Complete payment
- CancelBooking: Cancel and refund
- GetAll: List all bookings (Admin)

Business Logic:
- Validates event and ticket availability
- Creates multiple Ticket records (1 per ticket purchased)
- Expires pending bookings after 30 minutes
- Auto-restores tickets on cancellation
- Price locked at booking time


---

## Infrastructure Layer

The Infrastructure Layer implements **data access and external services**.

### GenericRepository<TEntity, TKey> - Generic Data Access

A generic repository that provides CRUD operations for any entity.

```
Purpose: Eliminate code duplication for database operations
```

Methods Provided:

```
Add(entity)                     - Insert entity
Update(entity)                  - Modify entity
Delete(entity)                  - Mark as deleted
GetById(id)                     - Retrieve by ID
GetAll()                        - Get all records
Find(predicate)                 - Query with filter
Query()                         - Get IQueryable for complex queries
```

Example Usage:
```csharp
// Get repository for Event entity
var eventRepo = unitOfWork.Repository<Event, int>();

// Add new event
await eventRepo.Add(newEvent);

// Update event
await eventRepo.Update(eventToUpdate);

// Get event by ID
var event = await eventRepo.GetById(1);

// Find events by condition
var organizedByUser = await eventRepo.Find(e => e.OrganizerId == userId);

// Complex queries
var query = eventRepo.Query()
    .Include(e => e.Tickets)
    .Where(e => e.Status == EventStatus.Published);
```

### UnitOfWork - Transaction Management

Coordinates multiple repositories in a single transaction.

```
Purpose: Ensure data consistency across multiple operations
```

Pattern:
```csharp
using (var unitOfWork = serviceProvider.GetService<IUnitOfWork>())
{
    // Multiple operations
    var eventRepo = unitOfWork.Repository<Event, int>();
    await eventRepo.Add(event);
    
    var categoryRepo = unitOfWork.Repository<Category, int>();
    await categoryRepo.Update(category);
    
    // All changes saved together (transaction)
    await unitOfWork.SaveChangesAsync();
    
    // If error: automatic rollback
}
```

Benefits:
- All-or-nothing execution (ACID compliance)
- No partial updates
- Automatic rollback on errors

### AppDbContext - Entity Framework Core Database Access

```csharp
public class AppDbContext : IdentityDbContext
{
    // DbSets define database tables
    public DbSet<Category> Categories { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<TicketType> TicketTypes { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
}
```

Features:
- Extends IdentityDbContext (includes User/Role tables)
- Lazy loading disabled (eager load with Include)
- Entity configurations applied from assembly
- Automatic timestamp updates (CreatedAt, UpdatedAt)

### Service Implementations

Each service implements corresponding interface with business logic.

#### BookingService Implementation

Key Methods:

**CreateBooking**
```
1. Validate event exists and not deleted
2. For each ticket type requested:
   - Verify type exists and available quantity >= requested
   - Create Ticket record for each quantity
   - Add to Booking.Tickets collection
   - Deduct from AvailableQuantity
3. Set booking expiration (30 mins from now)
4. Set status to Pending
5. Save all changes in transaction
```

**ConfirmBooking**
```
1. Verify booking exists and belongs to user (or Admin)
2. Check status is still Pending
3. Verify not expired
4. Update status to Confirmed
5. Store payment reference
6. Clear expiration time
7. Save changes
```

**CancelBooking**
```
1. Verify booking exists and user has permission
2. Check status is not already Cancelled
3. Update status to Cancelled
4. For each ticket:
   - Find TicketType
   - Restore AvailableQuantity
5. Save changes
```

---

## API Layer (Presentation)

Defines HTTP endpoints and handles requests/responses.

### Controller Pattern

Each controller:
- Inherits from ControllerBase
- Decorated with [ApiController] and [Route]
- Injects dependencies (services)
- Handles HTTP requests
- Returns JSON responses

```csharp
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;  // Dependency Injection
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        var booking = await _bookingService.CreateBooking(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id },
            ApiResponse<BookingDto>.Ok(booking, "Booking created"));
    }
}
```

### Authentication Middleware

```csharp
// Registered in Program.cs
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,         // Check token issuer
        ValidateAudience = true,       // Check intended audience
        ValidateLifetime = true,       // Check expiration
        ValidateIssuerSigningKey = true, // Verify token signature
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = signingKey
    };
});
```

Flow:
1. Client includes JWT in Authorization header: `Bearer <token>`
2. Middleware extracts and validates token
3. If valid: creates ClaimsPrincipal with user identity
4. If invalid: returns 401 Unauthorized
5. Endpoint accesses user via HttpContext.User

### Global Exception Middleware

```csharp
public class GlobalExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);  // Process request
        }
        catch (Exception ex)
        {
            // Handle exception and return 500 response
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail("Internal server error", new[] { ex.Message })
            );
        }
    }
}
```

Catches unhandled exceptions and returns consistent error response.

### HTTP Status Codes Used

```
200 OK              - Successful GET/PUT/DELETE
201 Created         - Successful POST (resource created)
204 No Content      - Successful operation with no data
400 Bad Request     - Invalid input data
401 Unauthorized    - Missing/invalid authentication
403 Forbidden       - Authenticated but no permission
404 Not Found       - Resource doesn't exist
500 Internal Error  - Server error
```

---

## Authentication & Authorization

### JWT (JSON Web Token) Flow

```
1. USER LOGS IN
   POST /api/auth/login
   {
       "email": "user@example.com",
       "password": "password123"
   }
   
2. SERVER VALIDATES
   - Look up user by email
   - Hash submitted password and compare
   - If valid: generate JWT token
   
3. TOKEN GENERATION
   Header: { typ: "JWT", alg: "HS256" }
   
   Payload (Claims):
   {
       "sub": "user-id-123",         // Subject (user ID)
       "email": "user@example.com",
       "role": "Organizer",           // Authorization role
       "iat": 1234567890,             // Issued at
       "exp": 1234571490              // Expires at
   }
   
   Signature: HMACSHA256(base64Header + "." + base64Payload, secretKey)
   
   Complete Token:
   eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0.jwt_signature
   
4. CLIENT STORES TOKEN
   localStorage, sessionStorage, or secure cookie
   
5. SUBSEQUENT REQUESTS
   GET /api/bookings/my-bookings
   Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0
   
6. SERVER VALIDATES TOKEN
   - Extract from Authorization header
   - Verify signature with secret key
   - Check expiration time
   - If valid: extract claims (user ID, role)
   
7. AUTHORIZE REQUEST
   - Check if endpoint requires specific role
   - Compare token role with required role
   - If match: proceed; else: 403 Forbidden
```

### Role-Based Authorization

```
[Authorize]                    // Any authenticated user
public IActionResult MyBooking() { }

[Authorize(Roles = "Admin")]   // Admin only
public IActionResult DeleteEvent() { }

[Authorize(Roles = "Organizer,Admin")]  // Organizer OR Admin
public IActionResult CreateEvent() { }

// Custom logic
if (!isAdmin && booking.UserId != userId)
{
    throw new UnauthorizedAccessException();  // User can only see own booking
}
```


---

## Database Design

### Entity-Relationship Diagram (ERD)

```
+---------------------+
�   AspNetUsers       �  (Identity Framework)
�---------------------�
� Id (PK)             �
� Email               �
� UserName            �
� PasswordHash        �
� CreatedAt           �
� UpdatedAt           �
+---------------------+
           �
      +---------------------------------------+
      �                                       �
      � OrganizerId (FK)                      � UserId (FK)
      �                                       �
   +--?-----------------+           +--------?------------+
   �      Event          �           �    Booking          �
   �---------------------�           �---------------------�
   � Id (PK)             �           � Id (PK)             �
   � Title               �           � BookingDate         �
   � Description         �           � ExpiresAt           �
   � StartDate           �           � TotalAmount         �
   � EndDate             �           � Status              �
   � VenueName           �           � PaymentReference    �
   � Address             �           � CreatedAt           �
   � ImageUrl            �           � UpdatedAt           �
   � Status              �           � IsDeleted           �
   � CategoryId (FK) ----+-----------� EventId (FK) -------+-----+
   � OrganizerId (FK) ---�           � UserId (FK) --------+-----�
   � CreatedAt           �           +--------------------+     �
   � UpdatedAt           �                     �                �
   � IsDeleted           �                     �                �
   +---------------------+             +-------?------------+  �
      �                                �     Ticket         �  �
      � EventId (FK)                   �---------------------�  �
      �                                � Id (PK)             �  �
      �                       +--------� AttendeeName        �  �
      �                       �        � TicketCode         �  �
      �                       �        � PriceAtBooking     �  �
      �                       �        � IsCheckedIn        �  �
      �                       �        � CheckedInAt        �  �
      �                       �        � BookingId (FK) ----+--+
      �                       �        � TicketTypeId (FK) -+-+
      �                       �        � CreatedAt          � �
   +--?------------------+    �        � UpdatedAt          � �
   �      Category       �    �        � IsDeleted          � �
   �---------------------�    �        +--------------------+ �
   � Id (PK)             �    �                               �
   � Name                �    �                               �
   � Description         �    �                               �
   � CreatedAt           �    �                               �
   � UpdatedAt           �    �                               �
   � IsDeleted           �    �                               �
   +---------------------+    �                               �
                              �                               �
                           +--?------------------+            �
                           �   TicketType        �            �
                           �---------------------�            �
                           � Id (PK)             �            �
                           � Name                �            �
                           � Price               �            �
                           � TotalQuantity       �            �
                           � AvailableQuantity   �?-----------+
                           � RowVersion          �
                           � EventId (FK) -------+-----+
                           � CreatedAt           �     �
                           � UpdatedAt           �     �
                           � IsDeleted           �     �
                           +---------------------+     �
                                                       �
                           (back to Event FK)----------+
```

### Key Database Design Decisions

#### 1. Soft Deletes (IsDeleted Flag)

Instead of deleting records, mark as deleted:

```sql
-- Hard delete (destructive, loses data)
DELETE FROM Events WHERE Id = 1;

-- Soft delete (preserves data)
UPDATE Events SET IsDeleted = 1 WHERE Id = 1;

-- Query excludes soft deleted records
SELECT * FROM Events WHERE IsDeleted = 0;
```

Benefits:
- Recover deleted records if needed
- Maintain referential integrity
- Audit trail of deletions
- No foreign key violations

#### 2. Ticket Quantity Tracking

TicketType has two quantities:

```
TotalQuantity = 100          // Original capacity
AvailableQuantity = 85       // After 15 bookings

When booking:   AvailableQuantity -= quantity ordered
When cancelling: AvailableQuantity += quantity ordered
```

Prevents overselling while allowing refunds.

#### 3. Price Historical Record

Ticket stores price at booking time:

```
// If TicketType.Price changes from $50 to $60
// Existing tickets still show $50 (PriceAtBooking)
// New bookings use $60

Ticket1: PriceAtBooking = $50 (old booking)
Ticket2: PriceAtBooking = $60 (new booking)
```

Important for:
- Invoice accuracy
- Historical reporting
- Preventing price disputes

#### 4. Concurrency Control (RowVersion)

TicketType includes RowVersion for concurrent booking safety:

```
// User 1 reads: AvailableQuantity = 10, RowVersion = 5
// User 2 reads: AvailableQuantity = 10, RowVersion = 5

// User 1 books 5 tickets
UPDATE TicketType SET AvailableQuantity = 5, RowVersion = 6 
WHERE Id = 1 AND RowVersion = 5;

// User 2 books 5 tickets (outdated RowVersion)
UPDATE TicketType SET AvailableQuantity = 5, RowVersion = 6 
WHERE Id = 1 AND RowVersion = 5;  // FAILS! (RowVersion now 6)
```

Prevents overselling with simultaneous bookings.

---

## Business Logic & Workflows

### ?? Complete Booking Workflow

**Timeline:**
```
T0: Customer creates booking
    - Status: Pending
    - Expires at: T0 + 30 minutes
    - Tickets: Reserved
    - AvailableQuantity: Reduced

T10 (Customer completes payment)
    - POST /api/bookings/1/confirm
    - Status: Confirmed
    - PaymentReference: "PAY-123456"
    - Expires: Cleared
    - Tickets: Final

T31 (If payment not made within 30 mins)
    - Booking auto-expires
    - Status: Still Pending
    - Tickets: Automatically released
    - AvailableQuantity: Restored
    - Customer must re-book

OR T20 (Customer cancels)
    - PUT /api/bookings/1/cancel
    - Status: Cancelled
    - Tickets: Returned to inventory
    - AvailableQuantity: Restored
    - Customer can re-book
```

### Event Organizer Workflow

```
1. Create Event
   POST /api/events
   - Provide: Title, Description, Dates, Venue, Category
   - Status set to: Draft
   - Only organizer can see (not public)

2. Add Ticket Types
   POST /api/events/1/tickets
   - Define: VIP ($100, 50 qty), Regular ($50, 200 qty), etc.
   - System tracks AvailableQuantity automatically

3. Publish Event
   PUT /api/events/1
   - Change Status: Draft -> Published
   - Now visible to customers

4. Monitor Bookings
   GET /api/bookings/event/1
   - See all bookings in real-time
   - Track sales and revenue

5. Event Completion
   - After event: Status -> Completed
   - Bookings are finalized
   - Refunds no longer possible
```

### Concurrency Example: Race Condition Prevention

**Scenario:** 1 VIP ticket left, 2 customers click "Buy" simultaneously

**Without concurrency control:**
```
Time | Customer 1          | Customer 2          | Available |
-----|---------------------|---------------------|-----------|
T0   | Reads: Available=1   | Reads: Available=1  | 1         |
T1   | Books 1 ticket      |                     |           |
T2   | Update: Available=0  |                     | 0         |
T3   |                     | Books 1 ticket      |           |
T4   |                     | Update: Available=0 | -1 ?    |
     | OVERSOLD!           |                     |           |
```

**With RowVersion (Optimistic Concurrency):**
```
Time | Customer 1          | Customer 2             | Available |
-----|---------------------|------------------------|-----------|
T0   | Read: Avail=1       | Read: Avail=1          | 1         |
     | RowVer=5            | RowVer=5               |           |
T1   | Books 1 ticket      |                        |           |
T2   | UPDATE WHERE        |                        |           |
     | RowVer=5            |                        |           |
     | SET RowVer=6        |                        | 0         |
     | SUCCESS ?           |                        |           |
T3   |                     | Books 1 ticket         |           |
T4   |                     | UPDATE WHERE           |           |
     |                     | RowVer=5               |           |
     |                     | SET RowVer=6           |           |
     |                     | FAILS! RowVer now 6 ?  |           |
     |                     | Show error message:    |           |
     |                     | "Tickets sold out"     |           |
```

Customer 2 must retry and sees correct availability.

### ?? Role-Based Authorization Examples

**Scenario 1: User updates own event**
```
PUT /api/events/5
User: Organizer (ID: "org-1")
Event: OrganizerId = "org-1" (owns it)

Authorization Check:
- User is Organizer? YES ?
- User owns event? YES ?
- Allow update ?
```

**Scenario 2: User updates someone else's event**
```
PUT /api/events/5
User: Organizer (ID: "org-2")
Event: OrganizerId = "org-1" (someone else's)

Authorization Check:
- User is Organizer? YES ?
- User owns event? NO ?
- Not Admin? YES ?
- Deny: 403 Forbidden
```

**Scenario 3: Admin updates anyone's event**
```
PUT /api/events/5
User: Admin
Event: OrganizerId = "org-1"

Authorization Check:
- User is Admin? YES ?
- Allow any event ?
```

---

## Design Patterns Used

### 1. Repository Pattern

**Purpose:** Abstract data access from business logic

**Benefits:**
- Change database without changing services
- Easy to unit test (mock repository)
- Centralized query logic

**Example:**
```csharp
// Service doesn't know HOW data is stored
public class EventService
{
    private readonly IGenericRepository<Event, int> _eventRepo;
    
    public async Task<Event> GetById(int id)
    {
        return await _eventRepo.GetById(id);  // Abstract call
    }
}

// Repository KNOWS database details
public class GenericRepository<TEntity, TKey> : IGenericRepository
{
    public async Task<TEntity> GetById(TKey id)
    {
        return await _context.Set<TEntity>().FindAsync(id);  // EF Core
    }
}

// Can swap implementation without changing service
// EF Core -> Dapper? Just change GenericRepository!
```

### 2. Unit of Work Pattern

**Purpose:** Coordinate multiple repositories in a transaction

**Benefits:**
- All-or-nothing execution (ACID)
- Automatic rollback on error
- Single SaveChanges() call

**Example:**
```csharp
using (var unitOfWork = new UnitOfWork(_context))
{
    var eventRepo = unitOfWork.Repository<Event, int>();
    var ticketRepo = unitOfWork.Repository<TicketType, int>();
    
    // Multiple operations
    var event = new Event { Title = "Concert" };
    await eventRepo.Add(event);
    
    var ticket = new TicketType { EventId = event.Id, Price = 50 };
    await ticketRepo.Add(ticket);
    
    // All saved together (transaction)
    await unitOfWork.SaveChangesAsync();
    
    // If error on ticket save, event save also rolls back
}
```

### 3. Dependency Injection Pattern

**Purpose:** Decouple components via constructor parameters

**Benefits:**
- Loose coupling
- Easy to test (inject mocks)
- Central configuration

**Example:**
```csharp
// Before DI (tightly coupled)
public class EventService
{
    private readonly AppDbContext _context = new AppDbContext();  // Hard dependency
}

// After DI (loosely coupled)
public class EventService
{
    private readonly AppDbContext _context;
    
    public EventService(AppDbContext context)  // Injected
    {
        _context = context;
    }
}

// In Program.cs (IoC Container)
builder.Services.AddScoped<AppDbContext>();
builder.Services.AddScoped<IEventService, EventService>();

// Container automatically creates and injects dependencies
var service = serviceProvider.GetService<IEventService>();
```

### 4. DTO (Data Transfer Object) Pattern

**Purpose:** Decouple API contracts from internal entities

**Benefits:**
- API changes don't expose database structure
- Validate input data
- Transform data for responses
- Prevent over/under-fetching

**Example:**
```csharp
// Domain Entity (internal)
public class Event
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string OrganizerId { get; set; }
    public ApplicationUser Organizer { get; set; }  // Could expose sensitive data
    public ICollection<TicketType> TicketTypes { get; set; }  // Circular reference
}

// API DTO (external contract)
public class EventSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    // Organizer not included
    // Tickets shown as count, not full objects
}

// API DTO (create request)
public class CreateEventDto
{
    [Required]
    public string Title { get; set; }  // Validation attributes
    
    [MaxLength(1000)]
    public string Description { get; set; }
}
```

### 5. Service Layer Pattern

**Purpose:** Encapsulate business logic separate from controllers

**Benefits:**
- Reusable logic (multiple controllers can use)
- Testable business rules
- Consistent error handling
- Single responsibility

**Example:**
```csharp
// Controller (thin)
[HttpPost]
public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
{
    var booking = await _bookingService.CreateBooking(dto, userId);
    return CreatedAtAction(nameof(GetById), new { id = booking.Id },
        ApiResponse<BookingDto>.Ok(booking));
}

// Service (thick, contains all business logic)
public class BookingService : IBookingService
{
    public async Task<BookingDto> CreateBooking(CreateBookingDto dto, string userId)
    {
        // Validation
        if (dto.Tickets.Count == 0)
            throw new InvalidOperationException("Must have tickets");
        
        // Load data
        var eventEntity = await _context.Events.FindAsync(dto.EventId);
        if (eventEntity == null)
            throw new KeyNotFoundException("Event not found");
        
        // Business logic
        var booking = new Booking
        {
            UserId = userId,
            EventId = dto.EventId,
            Status = BookingStatus.Pending,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
        };
        
        // Create tickets
        foreach (var ticketDto in dto.Tickets)
        {
            var ticketType = await _context.TicketTypes.FindAsync(ticketDto.TicketTypeId);
            if (ticketType.AvailableQuantity < ticketDto.Quantity)
                throw new InvalidOperationException("Not enough tickets");
            
            for (int i = 0; i < ticketDto.Quantity; i++)
            {
                booking.Tickets.Add(new Ticket
                {
                    TicketTypeId = ticketType.Id,
                    PriceAtBooking = ticketType.Price
                });
            }
            
            ticketType.AvailableQuantity -= ticketDto.Quantity;
        }
        
        // Persist
        await _context.Bookings.AddAsync(booking);
        await _unitOfWork.SaveChangesAsync();
        
        // Return
        return await MapBookingToDto(booking);
    }
}
```

### 6. Middleware Pattern

**Purpose:** Intercept HTTP request/response pipeline

**Benefits:**
- Global exception handling
- Authentication/Authorization
- Cross-cutting concerns
- Error logging

**Example:**
```csharp
// Middleware that runs for every request
public class GlobalExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            // Process request
            await next(context);
        }
        catch (KeyNotFoundException ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail("Resource not found", new[] { ex.Message })
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail("Access denied", new[] { ex.Message })
            );
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail("Server error", new[] { ex.Message })
            );
        }
    }
}

// Registered in Program.cs
app.UseMiddleware<GlobalExceptionMiddleware>();
```


---

## API Endpoints Documentation

### Complete Endpoint Reference

#### BASE URL
`http://localhost:5012/api`

#### Authentication Endpoints

**1. Register User**
```
POST /auth/register
Content-Type: application/json

Request:
{
    "email": "user@example.com",
    "password": "Password123!",
    "fullName": "John Doe",
    "role": "Customer"  // "Customer", "Organizer", or "Admin"
}

Response (201 Created):
{
    "success": true,
    "message": "User registered successfully",
    "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
        "email": "user@example.com",
        "fullName": "John Doe",
        "role": "Customer"
    }
}
```

**2. Login**
```
POST /auth/login
Content-Type: application/json

Request:
{
    "email": "user@example.com",
    "password": "Password123!"
}

Response (200 OK):
{
    "success": true,
    "message": "User logged in successfully",
    "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
        "email": "user@example.com",
        "fullName": "John Doe",
        "role": "Customer"
    }
}
```

**3. Get Current User**
```
GET /auth/me
Authorization: Bearer <token>

Response (200 OK):
{
    "success": true,
    "message": "Current user retrieved successfully",
    "data": {
        "id": "user-123",
        "email": "user@example.com",
        "fullName": "John Doe",
        "role": "Customer"
    }
}
```

---

#### Category Endpoints

**1. Get All Categories**
```
GET /categories
Authorization: (not required)

Response (200 OK):
{
    "success": true,
    "data": [
        {
            "id": 1,
            "name": "Music",
            "description": "Live music events"
        },
        {
            "id": 2,
            "name": "Sports",
            "description": "Sports events and competitions"
        }
    ]
}
```

**2. Create Category (Admin Only)**
```
POST /categories
Authorization: Bearer <admin_token>
Content-Type: application/json

Request:
{
    "name": "Technology",
    "description": "Tech conferences and workshops"
}

Response (201 Created):
{
    "success": true,
    "message": "Category created successfully",
    "data": {
        "id": 3,
        "name": "Technology",
        "description": "Tech conferences and workshops"
    }
}
```

---

#### Event Endpoints

**1. Get All Public Events**
```
GET /events
GET /events?pageNumber=1&pageSize=10&searchQuery=concert
Authorization: (not required)

Query Parameters:
- pageNumber: Page number (default: 1)
- pageSize: Results per page (default: 10)
- searchQuery: Search in title/description

Response (200 OK):
{
    "success": true,
    "data": {
        "pageNumber": 1,
        "pageSize": 10,
        "totalCount": 25,
        "data": [
            {
                "id": 1,
                "title": "Annual Music Festival",
                "description": "...",
                "startDate": "2025-06-15T18:00:00",
                "endDate": "2025-06-15T23:00:00",
                "location": "Central Park",
                "image": "https://...",
                "organizer": {
                    "id": "org-1",
                    "fullName": "John Organizer"
                },
                "category": {
                    "id": 1,
                    "name": "Music"
                },
                "status": "Published"
            }
        ]
    }
}
```

**2. Get Event Details**
```
GET /events/{eventId}
Authorization: (not required)

Response (200 OK):
{
    "success": true,
    "data": {
        "id": 1,
        "title": "Annual Music Festival",
        "description": "Join us...",
        "startDate": "2025-06-15T18:00:00",
        "endDate": "2025-06-15T23:00:00",
        "location": "Central Park",
        "category": { "id": 1, "name": "Music" },
        "organizer": { "id": "org-1", "fullName": "John Organizer" },
        "status": "Published",
        "ticketTypes": [
            {
                "id": 1,
                "name": "VIP",
                "price": 150,
                "availableQuantity": 25
            },
            {
                "id": 2,
                "name": "Regular",
                "price": 50,
                "availableQuantity": 150
            }
        ]
    }
}
```

**3. Create Event (Organizer/Admin)**
```
POST /events
Authorization: Bearer <organizer_token>
Content-Type: application/json

Request:
{
    "title": "Summer Concert",
    "description": "Live music event",
    "startDateTime": "2025-07-20T18:00:00",
    "endDateTime": "2025-07-20T23:00:00",
    "location": "City Hall",
    "categoryId": 1,
    "eventImage": "https://example.com/image.jpg"
}

Response (201 Created):
{
    "success": true,
    "message": "Event created successfully",
    "data": { /* full event object */ }
}
```

**4. Update Event (Own or Admin)**
```
PUT /events/{eventId}
Authorization: Bearer <organizer_token>
Content-Type: application/json

Request:
{
    "title": "Updated Event Title",
    "description": "Updated description",
    "startDateTime": "2025-07-20T18:00:00",
    "endDateTime": "2025-07-20T23:00:00",
    "location": "City Hall",
    "categoryId": 1,
    "eventImage": "https://example.com/image.jpg"
}

Response (200 OK): { /* updated event */ }
```

**5. Delete Event (Own or Admin)**
```
DELETE /events/{eventId}
Authorization: Bearer <organizer_token>

Response (200 OK):
{
    "success": true,
    "message": "Event deleted successfully"
}
```

---

#### Ticket Type Endpoints

**1. Get Event's Ticket Types**
```
GET /events/{eventId}/tickets
Authorization: (not required)

Response (200 OK):
{
    "success": true,
    "data": [
        {
            "id": 1,
            "name": "VIP",
            "price": 150,
            "totalQuantity": 50,
            "availableQuantity": 25
        },
        {
            "id": 2,
            "name": "Regular",
            "price": 50,
            "totalQuantity": 200,
            "availableQuantity": 150
        }
    ]
}
```

**2. Create Ticket Type (Organizer/Admin)**
```
POST /events/{eventId}/tickets
Authorization: Bearer <organizer_token>
Content-Type: application/json

Request:
{
    "name": "Early Bird",
    "description": "Special early bird pricing",
    "price": 40,
    "quantity": 100
}

Response (200 OK):
{
    "success": true,
    "message": "Ticket type created successfully",
    "data": { /* ticket type object */ }
}
```

**3. Update Ticket Type (Organizer/Admin)**
```
PUT /tickettypes/{ticketTypeId}
Authorization: Bearer <organizer_token>
Content-Type: application/json

Request:
{
    "name": "VIP Premium",
    "description": "Premium VIP access",
    "price": 200,
    "quantity": 30
}

Response (200 OK): { /* updated ticket type */ }
```

**4. Delete Ticket Type (Organizer/Admin)**
```
DELETE /tickettypes/{ticketTypeId}
Authorization: Bearer <organizer_token>

Response (200 OK):
{
    "success": true,
    "message": "Ticket type deleted successfully"
}
```

---

#### Booking Endpoints

**1. Create Booking**
```
POST /bookings
Authorization: Bearer <customer_token>
Content-Type: application/json

Request:
{
    "eventId": 1,
    "tickets": [
        {
            "ticketTypeId": 1,  // VIP
            "quantity": 2       // Buy 2 VIP tickets
        },
        {
            "ticketTypeId": 2,  // Regular
            "quantity": 1       // Buy 1 regular ticket
        }
    ]
}

Response (201 Created):
{
    "success": true,
    "message": "Booking created successfully. Please complete payment within 30 minutes.",
    "data": {
        "id": 1,
        "bookingDate": "2025-01-10T10:00:00",
        "expiresAt": "2025-01-10T10:30:00",
        "totalAmount": 350,  // 150*2 + 50*1
        "status": "Pending",
        "paymentReference": null,
        "tickets": [
            {
                "id": 1,
                "ticketTypeId": 1,
                "ticketTypeName": "VIP",
                "price": 150,
                "ticketNumber": "ABC123XYZ"
            },
            ...
        ]
    }
}
```

**2. Get My Bookings**
```
GET /bookings/my-bookings
Authorization: Bearer <customer_token>

Response (200 OK):
{
    "success": true,
    "data": [
        { /* booking 1 */ },
        { /* booking 2 */ }
    ]
}
```

**3. Get Booking Details**
```
GET /bookings/{bookingId}
Authorization: Bearer <customer_token>

Response (200 OK):
{
    "success": true,
    "data": { /* full booking with tickets */ }
}
```

**4. Confirm Booking (Complete Payment)**
```
PUT /bookings/{bookingId}/confirm
Authorization: Bearer <customer_token>
Content-Type: application/json

Request:
{
    "paymentReference": "STRIPE-PAY-123456"
}

Response (200 OK):
{
    "success": true,
    "message": "Booking confirmed successfully!",
    "data": {
        "id": 1,
        "status": "Confirmed",  // Changed from Pending
        "paymentReference": "STRIPE-PAY-123456",
        "expiresAt": null  // Cleared
    }
}
```

**5. Cancel Booking**
```
PUT /bookings/{bookingId}/cancel
Authorization: Bearer <customer_token>

Response (200 OK):
{
    "success": true,
    "message": "Booking cancelled successfully",
    "data": {
        "id": 1,
        "status": "Cancelled"
    }
}
```

**6. Get Event Bookings (Admin Only)**
```
GET /bookings/event/{eventId}
Authorization: Bearer <admin_token>

Response (200 OK):
{
    "success": true,
    "data": [ /* all bookings for event */ ]
}
```

**7. Get All Bookings (Admin Only)**
```
GET /bookings
Authorization: Bearer <admin_token>

Response (200 OK):
{
    "success": true,
    "data": [ /* all bookings system-wide */ ]
}
```

---

## Common Error Responses

**400 Bad Request** - Invalid input
```json
{
    "success": false,
    "message": "Invalid input",
    "errors": [
        "Title is required",
        "Event date must be in future"
    ]
}
```

**401 Unauthorized** - Missing/invalid token
```json
{
    "success": false,
    "message": "Unauthorized",
    "errors": ["Invalid token"]
}
```

**403 Forbidden** - Authenticated but no permission
```json
{
    "success": false,
    "message": "Access denied",
    "errors": ["You can only manage your own events"]
}
```

**404 Not Found** - Resource doesn't exist
```json
{
    "success": false,
    "message": "Resource not found",
    "errors": ["Event with ID 999 not found"]
}
```

**409 Conflict** - Business logic violation
```json
{
    "success": false,
    "message": "Operation failed",
    "errors": ["Not enough tickets available"]
}
```

**500 Internal Server Error** - Server error
```json
{
    "success": false,
    "message": "Internal server error",
    "errors": ["An unexpected error occurred"]
}
```

---

## Performance Considerations

### Query Optimization

```csharp
// SLOW: N+1 Query Problem
var events = await _context.Events.ToListAsync();
foreach (var evt in events)
{
    var organizer = evt.Organizer;  // Lazy load (N queries)
}

// FAST: Eager Loading
var events = await _context.Events
    .Include(e => e.Organizer)       // Load organizer upfront
    .Include(e => e.TicketTypes)     // Load ticket types
    .ToListAsync();                   // 1 query total
```

### Pagination

```
Without pagination: SELECT * FROM Events
// Returns thousands of records, slow for client

With pagination: SELECT * FROM Events LIMIT 10 OFFSET 0
// Returns 10 records per page, fast and efficient

API Response:
{
    "pageNumber": 1,
    "pageSize": 10,
    "totalCount": 500,
    "hasNextPage": true,
    "data": [...]
}
```

### Database Indexing

```
Recommended indexes:
- Events: (OrganizerId, Status)       -- Fast organizer queries
- TicketType: (EventId, AvailableQuantity) -- Fast availability check
- Booking: (UserId, Status)            -- Fast user booking queries
- Ticket: (TicketCode)                 -- Fast check-in lookup
```

---

## Security Best Practices Implemented

### 1. Password Hashing
```
User enters: "password123"
System hashes: bcrypt("password123") = "$2a$12$R9h/cIPz0gi.URNNGU3..."
Database stores: Hashed version only

Login verification:
Input: "password123"
Computed hash matches stored? YES -> Allow
```

### 2. JWT Token Security
```
Token contains:
- User ID
- Email
- Role
- Expiration (24 hours)
- Signature (HMAC-SHA256)

Cannot be tampered with - signature verification fails
Cannot be forged - only server knows signing key
Limited lifetime - expires in 24 hours
```

### 3. Role-Based Access Control
```
Admin-only endpoint:
[Authorize(Roles = "Admin")]
public IActionResult AdminAction() { }

Customer tries to access:
- Request includes JWT token
- Token decoded, role = "Customer"
- Required role = "Admin"
- Mismatch -> 403 Forbidden
```

### 4. Input Validation
```
[Required]
public string Title { get; set; }

[StringLength(50)]
public string Name { get; set; }

[Range(0.01, 10000)]
public decimal Price { get; set; }

Client sends invalid data:
- Title missing, Name too long, Price negative
- Server rejects with 400 Bad Request
```

---

## Conclusion

### Project Architecture Summary

```
+-----------------------------------------+
�   CLEAN ARCHITECTURE (4 Layers)         �
+-----------------------------------------�
� 1. API Layer (Controllers)               �
�    - HTTP request handling              �
�    - Input validation                   �
�    - Response formatting                �
+-----------------------------------------�
� 2. Application Layer (Services)          �
�    - Business logic                     �
�    - Data transformation (DTOs)         �
�    - Service contracts (Interfaces)     �
+-----------------------------------------�
� 3. Domain Layer (Entities)               �
�    - Core business rules               �
�    - Domain entities                   �
�    - Value objects                     �
+-----------------------------------------�
� 4. Infrastructure Layer (Data Access)    �
�    - Repository implementation         �
�    - Entity Framework Core              �
�    - Database migrations                �
+-----------------------------------------+
```

### Key Takeaways

1. **Layered Architecture** ensures separation of concerns
2. **Repository Pattern** abstracts data access
3. **Dependency Injection** enables loose coupling
4. **DTOs** protect internal entity structure
5. **JWT Authentication** provides secure token-based access
6. **Role-Based Authorization** controls feature access
7. **Soft Deletes** maintain data integrity
8. **Concurrency Control** prevents overselling
9. **Error Handling** provides consistent API responses
10. **Service Layer** centralizes business logic

This architecture is:
- ? Maintainable - Easy to understand and modify
- ? Testable - Services can be unit tested
- ? Scalable - New features don't break existing code
- ? Secure - Multiple layers of authentication/authorization
- ? Professional - Follows industry best practices

---

**Documentation Version:** 1.0  
**Last Updated:** January 2025  
**Project Status:** ? Production Ready
