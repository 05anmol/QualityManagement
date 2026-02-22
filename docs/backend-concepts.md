What DI actually means

Classes should declare what they need, not create it.

Good example:

public class AuthController
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }
}


Object creation is handled by the DI container, not the class.

How DI works in our project
builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddScoped<IUserRepository, UserRepository>();


Meaning:

When something asks for AppDbContext, DI knows how to create it

When something asks for IUserRepository, DI provides UserRepository

Real-world analogy
Software	Real World
Controller	Employee
DbContext	Laptop
DI Container	IT Department

Employees don’t buy laptops — they request them.

Interview one-liner

Dependency Injection reduces coupling by externalizing object creation,
improving testability and flexibility.

2. Service Lifetimes (VERY IMPORTANT)

ASP.NET Core asks:

How long should this object live?

There are 3 lifetimes.

Singleton
builder.Services.AddSingleton<MyService>();


One instance for entire application

Shared across all users

Mental model:

App start → one instance → reused everywhere


Use cases:

Logging

Configuration

Caching metadata

❌ Never use for DbContext (not thread-safe)

Transient
builder.Services.AddTransient<MyService>();


New instance every time requested

Mental model:

Controller → new instance
Service → new instance
Repository → new instance


Problems:

Performance overhead

No shared transaction

Scoped (MOST IMPORTANT)
builder.Services.AddDbContext<AppDbContext>();
// Scoped by default


Meaning:

One instance per HTTP request

Mental model:

Request A → DbContext A
Request B → DbContext B


Inside one request:

Same DbContext

Same transaction

Same change tracking

Between requests:

Fully isolated

Why DbContext must be scoped:

Thread safety

Transaction safety

Automatic cleanup

Interview one-liner:

Scoped lifetime ensures one DbContext per request, providing thread safety and transactional consistency.

3. Externalized Configuration

Bad practice:

UseNpgsql("Host=localhost;Password=postgres");


Problems:

Secrets in code

Recompile for every environment

Unsafe

Correct approach:

// appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=qualitydb"
}

builder.Configuration.GetConnectionString("DefaultConnection");


Mental model:

Code = logic

Config = environment

Same code runs in:

Local

QA

Production

Interview one-liner:

Externalized configuration allows environment-specific behavior without code changes.

4. EF Core (ORM)

EF Core is an Object-Relational Mapper.

It maps:

C# objects ↔ Database tables


Without EF Core:

Manual SQL

Boilerplate code

Error-prone

With EF Core:

_db.Users.Add(user);
await _db.SaveChangesAsync();


EF Core:

Generates SQL

Manages connections

Tracks changes

Handles transactions

5. EF Core wired via DI

This line wires everything:

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(connectionString));


What it does:

Registers DbContext in DI

Sets lifetime to Scoped

Configures PostgreSQL provider

Manages connection lifecycle

Request lifecycle:

HTTP Request
 → DbContext created
 → Queries executed
 → Request ends
 → DbContext disposed

6. EF Core Tools (Design-Time)

EF Core has two parts:

Runtime (queries, SaveChanges)

Tools (migrations, schema updates)

Tools run via:

dotnet ef migrations add
dotnet ef database update


Mental model:

EF Core tools are Git for database schema.

7. Migrations

Migration = versioned description of schema changes.

Flow:

Entity change
 → Migration created
 → Migration applied
 → History recorded


Important table:

__EFMigrationsHistory


This prevents:

Duplicate schema changes

Out-of-order updates

8. Docker (Conceptual)
Image

Blueprint

Read-only

Contains OS + software

Container

Running instance of image

Has state

Can start/stop

Our example:

image: postgres:15


Docker provides:

Consistent environments

No system pollution

Production-like setup

9. Password Hashing

Passwords must never be stored as plain text.

Our learning implementation:

using var sha256 = SHA256.Create();
var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
return Convert.ToBase64String(bytes);


Concept:

Password
 → One-way hash
 → Store hash


During login:

Input password → hash → compare


Note:

SHA256 is for learning

Production uses bcrypt / PBKDF2 / ASP.NET Identity

Interview one-liner:

Passwords are never stored or compared directly, only their hashes.

Final Interview Summary

“I built a .NET 8 backend using Clean Architecture.
I used dependency injection with scoped DbContext to ensure one database context per request.
Configuration was externalized for environment flexibility.
EF Core with migrations handled schema versioning.
PostgreSQL ran in Docker.
Security was handled using password hashing with a pluggable design.”
