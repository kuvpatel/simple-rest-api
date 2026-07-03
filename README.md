# Simple REST API

A RESTful ASP.NET Core Web API built using a layered architecture that separates the API, application logic, domain model, and infrastructure concerns.

## Technology Stack

* .NET 9
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Swagger / OpenAPI
* Dependency Injection
* Repository Pattern
* Service Layer
* DTO Pattern

---

# Solution Structure

```
Simple-Rest-Api.sln
│
├── Simple-Rest-Api
│   ├── Controllers
│   ├── Properties
│   ├── Program.cs
│   └── appsettings.json
│
├── Simple-Rest-Api.Application
│   ├── Common
│   ├── DTOs
│   ├── Interfaces
│   ├── Ioc
│   ├── Mapper
│   └── Services
│
├── Simple-Rest-Api.Domain
│   └── Entities
│
└── Simple-Rest-Api.Infrastructure
    ├── Ioc
    └── Repositories
```

---

# Project Responsibilities

## Simple-Rest-Api

Contains the presentation layer.

Responsibilities:

* API Controllers
* Dependency Injection configuration
* Swagger configuration
* Application startup
* Configuration (appsettings.json)

---

## Simple-Rest-Api.Application

Contains the business logic.

Responsibilities:

* Service implementations
* DTOs
* Mapping between entities and DTOs
* Interfaces
* Common application utilities

---

## Simple-Rest-Api.Domain

Contains the domain model.

Responsibilities:

* Business entities
* Domain objects

Example entity:

```csharp
public class Customer
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public DateTime CreatedDate { get; set; }
	
	public DateTime ModfiedDate { get; set; }
	
	public bool IsActive { get; set; }
}
```

---

## Simple-Rest-Api.Infrastructure

Contains the data access layer.

Responsibilities:

* Entity Framework Core repositories
* Database access
* Dependency Injection registrations

---

# Architecture

```
                HTTP Request
                     │
                     ▼
              CustomersController
                     │
                     ▼
              CustomerService
                     │
                     ▼
           CustomerRepository
                     │
                     ▼
             Entity Framework Core
                     │
                     ▼
                 SQL Server
```

---

# Customer API

## Get All Customers

| Method | Endpoint         |
| ------ | ---------------- |
| GET    | `/api/customers` |

Returns all customers.

---

## Get Customer By Id

| Method | Endpoint              |
| ------ | --------------------- |
| GET    | `/api/customers/{id}` |

Returns a single customer.

---

## Create Customer

| Method | Endpoint         |
| ------ | ---------------- |
| POST   | `/api/customers` |

Request

```json
{
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@example.com"
}
```

---

## Update Customer

| Method | Endpoint              |
| ------ | --------------------- |
| PUT    | `/api/customers/{id}` |

Request

```json
{
  "firstName": "John",
  "lastName": "Johnson",
  "email": "john.johnson@example.com"
}
```

---

## Delete Customer

| Method | Endpoint              |
| ------ | --------------------- |
| DELETE | `/api/customers/{id}` |

Deletes the specified customer.

---

# Customer Response

```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@example.com"
  "isActive": 1,
  "createdDate": "2026-07-03T10:30:00Z"
}
```

---

# HTTP Status Codes

| Status                    | Description                 |
| ------------------------- | --------------------------- |
| 200 OK                    | Request successful          |
| 201 Created               | Resource created            |
| 204 No Content            | Resource updated or deleted |
| 400 Bad Request           | Invalid request             |
| 404 Not Found             | Resource not found          |
| 500 Internal Server Error | Unexpected server error     |

---

# Running the Application

Run the database scripts in the Scripts folder:

1. Create Table.sql
2. Create Data.sql
3. Create Additional Data.sql


Update the SQL Server connection string in `appsettings.json`.

```json
{
  "ApiSettings": {
    "DatabaseConnectionString": "Server=localhost;Database=SimpleCustomerDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Run the application:

```bash
dotnet run
```

The Swagger UI will be available at:

```
https://localhost:7299/swagger
```
