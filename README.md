# Order Management API

A small ASP.NET Core Web API for managing customers, their profiles and orders, built with Clean Architecture, DDD, CQRS and EF Core Code First.

## Tech Stack

.NET 10, ASP.NET Core Web API, EF Core 10 with SQLite, MediatR 12.5.0, FluentValidation, Swashbuckle, xUnit and NSubstitute.

## How to Run

You need the .NET 10 SDK installed.

```bash
git clone https://github.com/Bhanusri-Pasupuleti/OrderManagement.git
cd OrderManagement
dotnet tool restore
dotnet build
cd src/OrderManagement.Api
dotnet ef database update --project ../OrderManagement.Infrastructure
dotnet run
```

## Swagger

While the app is running, open http://localhost:5101/swagger. Swagger is enabled only in the Development environment.

## Endpoints

- POST /api/customers creates a customer with a profile.
- GET /api/customers/{customerId} returns a customer with their profile and orders.
- GET /api/customers/{customerId}/orders returns all orders for a customer.
- POST /api/orders creates an order for an existing customer.

## Project Structure

The solution has four projects under src and one test project under tests.

- OrderManagement.Domain contains the entities and business rules. It has no dependencies on any other project or package.
- OrderManagement.Application contains the commands, queries, validators and the interfaces for data access.
- OrderManagement.Infrastructure contains EF Core, the repositories, the Unit of Work and the migrations.
- OrderManagement.Api contains the controllers, error handling and Swagger setup.
- OrderManagement.UnitTests contains the unit tests.

Dependencies point inward. The Api depends on Application, and Application depends on Domain. Infrastructure implements the interfaces defined in Application, so business logic never depends on the database.

## Design Approach: DDD

I chose DDD because the requirements are mainly about entities and business rules.

Customer is an aggregate root that owns its CustomerProfile. The profile is always created inside Customer.Create, and it uses the customer's ID as its own primary key, so each customer has exactly one profile.

Order is a separate aggregate that refers to its customer by CustomerId, because a customer can have an unlimited number of orders.

Entities use private setters and factory methods that check the business rules, so an invalid entity cannot be created.

## CQRS

Reads and writes are kept separate.

The commands are CreateCustomer and CreateOrder. They change data and return the ID of the new record.

The queries are GetCustomerById and GetOrdersByCustomerId. They only read data, use AsNoTracking, and return DTOs instead of entities.

Controllers send every request through MediatR. A pipeline behavior called ValidationBehavior runs the validators before each handler, so the handlers contain no validation code.

## Validation

FluentValidation checks every request. For example, the customer name is required, the order total must be greater than zero, and the customer must exist before an order is created. The domain checks the same rules again as a safety net.

Errors are returned in the standard ProblemDetails format: 400 for validation errors, 422 for business rule violations and 500 for unexpected errors.

## Repository and Unit of Work

The repositories are only reached through IUnitOfWork. The repository classes are internal to the Infrastructure project, so no other code can use them directly.

Both repositories share the same DbContext. EF Core change tracking records every added entity, and a single SaveChangesAsync call saves all changes in one transaction. The UnitOfWork class stays thin and passes the work on to EF Core instead of reimplementing it.

## Migrations

The database is created Code First from the C# classes. The relationships are configured with the Fluent API: Customer to CustomerProfile is one-to-one, and Customer to Order is one-to-many.

To add a migration and update the database, run these commands from the src/OrderManagement.Api folder:

```bash
dotnet ef migrations add <Name> --project ../OrderManagement.Infrastructure --output-dir Persistence/Migrations
dotnet ef database update --project ../OrderManagement.Infrastructure
```

## Tests

Run all tests with `dotnet test`.

There are 18 tests. They cover the domain rules, the CreateOrder command and its validator using NSubstitute fakes, and both queries using a SQLite in-memory database.
