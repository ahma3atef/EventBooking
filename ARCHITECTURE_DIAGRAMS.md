# System Architecture Visualization

## Complete System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           CLIENT APPLICATION                               │
│                      (Web/Mobile Frontend)                                  │
│                                                                             │
│  User Actions: Login, Browse Events, Book Tickets, Make Payment           │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
						HTTP Request/Response (JSON)
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                        API GATEWAY / LOAD BALANCER                         │
│                                                                             │
│  - Route requests to appropriate servers                                   │
│  - SSL/TLS encryption                                                      │
│  - Rate limiting                                                           │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                    ASP.NET CORE WEB API (Presentation)                    │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                      MIDDLEWARE PIPELINE                            │   │
│  │  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐           │   │
│  │  │ Logging  │→ │ Exception│→ │Auth/JWT  │→ │ Routing  │ →        │   │
│  │  └──────────┘  └──────────┘  └──────────┘  └──────────┘           │   │
│  └────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                         CONTROLLERS                                 │   │
│  │  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐           │   │
│  │  │  Auth    │  │  Events  │  │  Bookings│  │Categories│           │   │
│  │  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘           │   │
│  │       │             │             │             │                 │   │
│  │  ┌────▼─────────────▼─────────────▼─────────────▼──┐               │   │
│  │  │          Dependency Injection Container          │               │   │
│  │  │  Inject: Services, Repositories, DbContext      │               │   │
│  │  └────────────────────────────────────────────────┘               │   │
│  └────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                 APPLICATION LAYER (Business Logic)                         │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                     SERVICE INTERFACES                             │   │
│  │  ┌────────────┐  ┌────────────┐  ┌────────────┐  ┌────────────┐  │   │
│  │  │IAuthService│  │IEventService│ │IBookingServ│ │ICategoryServ  │   │
│  │  └──────┬─────┘  └──────┬──────┘  └──────┬────┘  └──────┬────────┘   │
│  └─────────┼────────────────┼─────────────────┼──────────────┼──────────┘   │
│            │                │                │              │             │
│  ┌─────────▼────────────────▼─────────────────▼──────────────▼──────────┐   │
│  │                   SERVICE IMPLEMENTATIONS                            │   │
│  │  ┌────────────────────────────────────────────────────────────────┐  │   │
│  │  │  EventService                                                  │  │   │
│  │  │  - CreateEvent()         - GetPublicEvents()                  │  │   │
│  │  │  - UpdateEvent()         - GetOrganizerEvents()               │  │   │
│  │  │  - DeleteEvent()                                              │  │   │
│  │  │  Validations:                                                 │  │   │
│  │  │  - Check organizer permission                                 │  │   │
│  │  │  - Validate dates (start < end)                               │  │   │
│  │  │  - Ensure category exists                                     │  │   │
│  │  │  - Soft delete logic                                          │  │   │
│  │  └────────────────────────────────────────────────────────────────┘  │   │
│  │  ┌────────────────────────────────────────────────────────────────┐  │   │
│  │  │  BookingService                                                │  │   │
│  │  │  - CreateBooking()       - ConfirmBooking()                   │  │   │
│  │  │  - CancelBooking()       - GetUserBookings()                  │  │   │
│  │  │  - GetEventBookings()                                          │  │   │
│  │  │  Business Logic:                                              │  │   │
│  │  │  - Validate tickets available                                 │  │   │
│  │  │  - Deduct from AvailableQuantity                              │  │   │
│  │  │  - Set 30-min expiration                                      │  │   │
│  │  │  - Lock price at booking time                                 │  │   │
│  │  │  - Handle payment confirmation                                │  │   │
│  │  │  - Restore tickets on cancellation                            │  │   │
│  │  └────────────────────────────────────────────────────────────────┘  │   │
│  └────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                      DATA TRANSFER OBJECTS                         │   │
│  │  CreateEventDto → EventService → EventDetailsDto                   │   │
│  │  CreateBookingDto → BookingService → BookingDto                    │   │
│  │  (Transformation & Security)                                       │   │
│  └────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                     DOMAIN LAYER (Business Rules)                          │
│                                                                             │
│  ENTITIES:                                                                  │
│  ┌─────────────────┬─────────────────┬──────────────────┐                 │
│  │   ApplicationUser │      Event      │    Category     │                 │
│  │  - Id            │  - Id           │  - Id           │                 │
│  │  - Email         │  - Title        │  - Name         │                 │
│  │  - PasswordHash  │  - StartDate    │  - Description  │                 │
│  │  - Role          │  - OrganizerId  │  - CreatedAt    │                 │
│  └─────────────────┴─────────────────┴──────────────────┘                 │
│                                                                             │
│  ┌─────────────────┬─────────────────┬──────────────────┐                 │
│  │   TicketType    │     Booking     │      Ticket      │                 │
│  │  - Id           │  - Id           │  - Id            │                 │
│  │  - Name         │  - UserId       │  - TicketCode    │                 │
│  │  - Price        │  - EventId      │  - PriceAtBooking│                 │
│  │  - Total Qty    │  - TotalAmount  │  - IsCheckedIn   │                 │
│  │  - Available Qty│  - Status       │  - BookingId     │                 │
│  │  - RowVersion   │  - ExpiresAt    │  - TicketTypeId  │                 │
│  └─────────────────┴─────────────────┴──────────────────┘                 │
│                                                                             │
│  ENUMS:                                                                     │
│  - EventStatus: Draft, Published, Cancelled, Completed                    │
│  - BookingStatus: Pending, Confirmed, Cancelled                           │
│                                                                             │
│  KEY BUSINESS RULES:                                                        │
│  • Soft deletion (IsDeleted flag)                                         │
│  • Automatic timestamp updates (CreatedAt, UpdatedAt)                     │
│  • Role-based entity restrictions (Organizer owns events)                 │
│  • Quantity tracking (Total vs Available)                                 │
│  • Price history (PriceAtBooking)                                         │
│  • Concurrency control (RowVersion)                                       │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                  INFRASTRUCTURE LAYER (Data Access)                        │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                      REPOSITORY PATTERN                            │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  IGenericRepository<TEntity, TKey>                         │   │   │
│  │  │  - Add(entity)        - Update(entity)                   │   │   │
│  │  │  - Delete(entity)     - GetById(id)                      │   │   │
│  │  │  - GetAll()           - Find(predicate)                  │   │   │
│  │  │  - Query()            (IQueryable for complex queries)   │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  │                            ↓                                       │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  GenericRepository<TEntity, TKey>                          │   │   │
│  │  │  - Implements: Get, Add, Update, Delete, Query            │   │   │
│  │  │  - Uses DbContext.Set<TEntity>()                          │   │   │
│  │  │  - Handles AsNoTracking, Where, etc.                      │   │   │
│  │  │  - Used by: ALL entities (Event, Booking, etc.)          │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  └────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                  UNIT OF WORK PATTERN                             │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  IUnitOfWork                                               │   │   │
│  │  │  - Repository<TEntity, TKey>()   (Get specific repo)      │   │   │
│  │  │  - SaveChangesAsync()            (Save all changes)       │   │   │
│  │  │  - Dispose()                     (Release resources)      │   │   │
│  │  │                                                            │   │   │
│  │  │  Usage: Coordinate multiple repositories in transaction   │   │   │
│  │  │  Ensures: All-or-nothing execution (ACID compliance)      │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  │                            ↓                                       │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  UnitOfWork (Implementation)                               │   │   │
│  │  │  - _context (AppDbContext)                                │   │   │
│  │  │  - _repositories (Dictionary of repos)                    │   │   │
│  │  │  - Lazy initialization of repositories                   │   │   │
│  │  │  - Automatic SaveChangesAsync()                          │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  └────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                 ENTITY FRAMEWORK CORE                             │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  AppDbContext                                              │   │   │
│  │  │  - Extends: IdentityDbContext (includes Users/Roles)      │   │   │
│  │  │  - DbSet<Category> Categories                             │   │   │
│  │  │  - DbSet<Event> Events                                    │   │   │
│  │  │  - DbSet<TicketType> TicketTypes                          │   │   │
│  │  │  - DbSet<Booking> Bookings                                │   │   │
│  │  │  - DbSet<Ticket> Tickets                                  │   │   │
│  │  │  - OnModelCreating(): Apply configurations               │   │   │
│  │  │    (relationships, constraints, indexes)                  │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  │  ┌────────────────────────────────────────────────────────────┐   │   │
│  │  │  Entity Configurations (Fluent API)                        │   │   │
│  │  │  - Define relationships (1-to-Many, Many-to-1)            │   │   │
│  │  │  - Set constraints (Required, MaxLength)                  │   │   │
│  │  │  - Configure indexes (Performance optimization)           │   │   │
│  │  │  - Set default values                                     │   │   │
│  │  │  - Configure soft delete (global query filter)            │   │   │
│  │  └────────────────────────────────────────────────────────────┘   │   │
│  └────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌────────────────────────────────────────────────────────────────────┐   │
│  │                     DATABASE MIGRATIONS                           │   │
│  │  - Initial: Create all tables                                     │   │
│  │  - Migration 1: Add IsDeleted column                              │   │
│  │  - Migration 2: Add indexes for performance                       │   │
│  │  - etc.                                                           │   │
│  │  Managed via: Entity Framework Core CLI                          │   │
│  └────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────┘
									  ↓
┌─────────────────────────────────────────────────────────────────────────────┐
│                    SQL SERVER DATABASE                                      │
│                                                                             │
│  TABLES:                                                                    │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐                     │
│  │ AspNetUsers  │  │   Category   │  │    Events    │                     │
│  ├──────────────┤  ├──────────────┤  ├──────────────┤                     │
│  │ Id (PK)      │  │ Id (PK)      │  │ Id (PK)      │                     │
│  │ Email        │  │ Name         │  │ Title        │                     │
│  │ PasswordHash │  │ Description  │  │ OrganizerId  │ ──→ (FK) Users      │
│  │ ...          │  │ CreatedAt    │  │ CategoryId   │ ──→ (FK) Categories │
│  └──────────────┘  │ UpdatedAt    │  │ ...          │                     │
│                    │ IsDeleted    │  └──────────────┘                     │
│                    └──────────────┘                                        │
│                                                                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐                     │
│  │  TicketType  │  │   Booking    │  │    Ticket    │                     │
│  ├──────────────┤  ├──────────────┤  ├──────────────┤                     │
│  │ Id (PK)      │  │ Id (PK)      │  │ Id (PK)      │                     │
│  │ Name         │  │ UserId       │ ─→ (FK) Users   │                     │
│  │ Price        │  │ EventId      │ ─→ (FK) Events  │                     │
│  │ AvailableQty │  │ TotalAmount  │  │ TicketCode   │                     │
│  │ EventId      │ ─→ (FK) Events   │  │ BookingId    │ ──→ (FK) Booking   │
│  │ RowVersion   │  │ Status       │  │ TicketTypeId │ ──→ (FK) TicketType│
│  │ ...          │  │ ExpiresAt    │  │ ...          │                     │
│  └──────────────┘  │ ...          │  └──────────────┘                     │
│                    └──────────────┘                                        │
│                                                                             │
│  INDEXES:                                                                   │
│  - Events: (OrganizerId, Status) - Fast organizer queries                 │
│  - TicketType: (EventId, AvailableQuantity) - Availability check         │
│  - Booking: (UserId, Status) - Customer booking history                  │
│  - Ticket: (TicketCode) - Fast check-in lookup                           │
│                                                                             │
│  CONSTRAINTS:                                                               │
│  - Foreign Keys: Maintain referential integrity                           │
│  - Not Null: Required fields (Title, Email, etc.)                         │
│  - Unique: Email (users), TicketCode (tickets)                           │
│  - Check: Price > 0, Quantity ≥ 0                                        │
└─────────────────────────────────────────────────────────────────────────────┘
```

## Request Lifecycle Example: Creating a Booking

```
1. CLIENT SENDS REQUEST
   POST /api/bookings
   {
	   "eventId": 1,
	   "tickets": [{"ticketTypeId": 1, "quantity": 2}]
   }
   Authorization: Bearer <jwt_token>

2. API GATEWAY
   - Validates SSL/TLS
   - Routes to EventBooking.API server
   - Rate limiting check

3. MIDDLEWARE PIPELINE
   - Logging middleware: Log incoming request
   - Exception middleware: Wrap in try-catch
   - JWT middleware: Extract and validate token
   - Routing middleware: Match to BookingsController.CreateBooking()

4. CONTROLLER (Presentation Layer)
   BookingsController.CreateBooking(CreateBookingDto dto)
   - Receives DTO
   - Gets current user ID from JWT claims
   - Calls _bookingService.CreateBooking(dto, userId)

5. SERVICE (Application Layer)
   BookingService.CreateBooking(CreateBookingDto dto, string userId)

   a) VALIDATION
	  - Check: dto.Tickets.Count > 0
	  - Check: Event exists (await _context.Events.FindAsync(eventId))
	  - Check: Event not deleted and not cancelled

   b) BUSINESS LOGIC
	  - Create Booking entity
	  - Set Status = Pending, ExpiresAt = Now + 30 mins
	  - For each ticket requested:
		* Find TicketType
		* Check: AvailableQuantity >= quantity
		* Create Ticket entity for each quantity
		* Update: TicketType.AvailableQuantity -= quantity
		* Calculate: Booking.TotalAmount += TicketType.Price * quantity

   c) PERSISTENCE
	  - await _context.Bookings.AddAsync(booking)
	  - await _unitOfWork.SaveChangesAsync()

   d) TRANSFORMATION
	  - Convert Booking → BookingDto
	  - Return BookingDto

6. REPOSITORY LAYER (Infrastructure)
   GenericRepository.Add(booking)
   - _context.Set<Booking>().AddAsync(booking)
   - Marks entity as Added in DbContext

7. UNIT OF WORK
   UnitOfWork.SaveChangesAsync()
   - Collects all changes (Added, Modified, Deleted entities)
   - Calls _context.SaveChangesAsync()

8. ENTITY FRAMEWORK
   DbContext.SaveChangesAsync()
   - Builds SQL INSERT/UPDATE statements
   - Executes commands in database transaction
   - If error: Automatic rollback

9. DATABASE
   SQL SERVER
   - INSERT INTO Bookings (...)
   - INSERT INTO Tickets (...)
   - UPDATE TicketTypes SET AvailableQuantity = ...
   - COMMIT transaction

10. RESPONSE BACK TO CONTROLLER
	BookingDto returned to Controller
	Controller wraps in ApiResponse<BookingDto>

11. CONTROLLER RETURNS HTTP RESPONSE
	HTTP 201 Created
	Location: /api/bookings/1
	{
		"success": true,
		"message": "Booking created successfully",
		"data": { /* BookingDto */ }
	}

12. MIDDLEWARE PIPELINE (Reverse)
	- Response middleware: Set headers
	- Logging middleware: Log response
	- Compression: Gzip if needed

13. API GATEWAY
	- SSL/TLS encryption
	- Send to client

14. CLIENT RECEIVES RESPONSE
	- Parse JSON
	- Extract booking ID
	- Display booking details
	- Show "30 minutes to pay" message
	- Redirect to payment screen
```

## Security Flow: Request with JWT Token

```
1. CLIENT PREPARES REQUEST
   Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

2. API GATEWAY
   - Validates SSL/TLS (encrypted transmission)

3. JWT MIDDLEWARE
   - Extracts token from Authorization header
   - Splits: "Bearer " + token

4. TOKEN VALIDATION
   a) SIGNATURE VERIFICATION
	  - Decode token (base64 decode)
	  - Extract: Header, Payload, Signature
	  - Recompute signature using server secret:
		HMACSHA256(Header + Payload, SecretKey)
	  - Compare recomputed vs received signature
	  - If mismatch: Token tampered, REJECT (401)

   b) EXPIRATION CHECK
	  - Extract exp claim from payload
	  - Check: exp > current_time
	  - If expired: REJECT (401)

   c) ISSUER & AUDIENCE CHECK
	  - Verify: iss claim matches expected issuer
	  - Verify: aud claim matches expected audience
	  - If mismatch: REJECT (401)

5. EXTRACT CLAIMS
   - User ID: "user-123"
   - Email: "user@example.com"
   - Role: "Customer"
   - Create ClaimsPrincipal from claims

6. POPULATE HttpContext.User
   - HttpContext.User = ClaimsPrincipal
   - Now controller can access User identity

7. AUTHORIZATION CHECK
   - If endpoint has [Authorize(Roles = "Admin")]
   - Check: HttpContext.User.IsInRole("Admin")
   - If role not present: REJECT (403 Forbidden)

8. CONTROLLER ACTION
   - Access userId via _currentUserService.UserId
   - Use for data access control:
	 if (booking.UserId != userId && !isAdmin)
		 throw new UnauthorizedAccessException();

9. RESPONSE
   - If authorized: Execute action, return 200/201/etc.
   - If not authorized: Return 403 Forbidden
   - If token invalid: Return 401 Unauthorized
```

---

**Last Updated:** January 2025  
**Documentation Version:** 1.0
