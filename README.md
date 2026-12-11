# SwiftLite – .NET 10 Microservices Ride-Hailing System

SwiftLite is a ride-hailing backend system developed with **.NET 10 and Microservices Architecture**. The system manages the complete ride lifecycle, including trip creation, driver matching, dynamic pricing, driver assignment, and payment processing.

This project is developed as part of the Software Architecture course at **Saigon University (SGU)**.

## 1. Project Overview

SwiftLite is designed around three core microservices:

- **Trip Service** – Manages trip creation, trip status transitions, driver assignment, and ride lifecycle.
- **Matching & Pricing Service** – Manages driver availability, finds nearby drivers, and calculates ride fares using different pricing strategies.
- **Payment Service** – Processes payments, manages refunds, and records financial transactions in a ledger.

An API Gateway provides a unified entry point for client requests, while RabbitMQ supports asynchronous communication between services.

## 2. System Architecture

```mermaid
flowchart TD
    Client["Rider / Driver Client"]
    Gateway["API Gateway (YARP)"]

    Trip["Trip Service"]
    Matching["Matching & Pricing Service"]
    Payment["Payment Service"]

    SQL[("SQL Server")]
    Mongo[("MongoDB")]
    PostgreSQL[("PostgreSQL")]

    RabbitMQ[["RabbitMQ"]]

    Client --> Gateway

    Gateway --> Trip
    Gateway --> Matching
    Gateway --> Payment

    Trip --> SQL
    Matching --> Mongo
    Payment --> PostgreSQL

    Trip <--> |"REST"| Matching

    Trip --> |"Payment request event"| RabbitMQ
    RabbitMQ --> Payment

    Payment --> |"Payment result event"| RabbitMQ
    RabbitMQ --> Trip
```

### Database Design

| Service | Database | Responsibility |
|---|---|---|
| Trip Service | SQL Server | Trip information and lifecycle |
| Matching & Pricing Service | MongoDB | Driver information and geospatial queries |
| Payment Service | PostgreSQL | Payments, refunds, and ledger entries |

Each microservice owns its data and database responsibilities.

## 3. Technology Stack

| Category | Technologies |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| API Gateway | YARP |
| Database | SQL Server, MongoDB, PostgreSQL |
| Messaging | RabbitMQ |
| ORM | Entity Framework Core |
| API Documentation | Swagger / OpenAPI |
| Testing | xUnit |
| Containerization | Docker, Docker Compose |
| Version Control | Git, GitHub |

## 4. Main Features

### Trip Service
- Create and manage trips.
- Calculate estimated trip distance and duration.
- Manage trip status transitions.
- Accept or reject ride quotations.
- Assign and reassign drivers.
- Handle driver rejection attempts.
- Publish payment events through the Outbox pattern.

### Matching & Pricing Service
- Create and manage drivers.
- Manage driver availability (Available, Busy, Offline).
- Find nearby available drivers using MongoDB geospatial queries.
- Reserve drivers for trips.
- Support multiple pricing strategies:
  - Standard Pricing
  - Surge Pricing
  - Promotion Pricing

### Payment Service
- Create and process payments.
- Prevent duplicate payment processing using idempotency keys.
- Manage payment status.
- Record Debit and Credit ledger entries.
- Process refund requests.
- Publish payment result events through RabbitMQ.

**Note:** The current project uses a mock payment gateway for demonstration and testing. It does not charge real bank accounts or payment cards.

## 5. Ride Lifecycle

The system supports the following business flows:

### Flow 1 – Successful Ride

1. Rider creates a trip.
2. System calculates the estimated fare.
3. Rider accepts the quotation.
4. Matching Service assigns an available driver.
5. Driver accepts the trip.
6. Driver updates the trip status to EnRoute.
7. Driver picks up the rider.
8. Driver completes the ride.
9. Trip Service publishes a payment request.
10. Payment Service processes the payment.
11. Payment Service publishes the payment result.
12. Trip Service updates the trip status to Paid.

### Flow 2 – Rider Rejects the Price

1. Rider creates a trip.
2. System calculates the estimated fare.
3. Rider rejects the quotation.
4. The trip is cancelled.

### Flow 3 – Driver Rejects the Trip

1. Rider creates a trip.
2. Rider accepts the quotation.
3. Matching Service assigns a driver.
4. The driver rejects the trip.
5. The system attempts to assign another driver.
6. If the maximum rejection limit is reached, the trip becomes Failed.

## 6. Getting Started

### Prerequisites

Install the following tools:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Git](https://git-scm.com/)
- Visual Studio 2022 or Visual Studio Code

### Clone the Repository

```bash
git clone https://github.com/tranphuthien1509-prog/swiftlite.git
cd swiftlite
```

### Configure Environment Variables

Configure the database credentials and connection strings before starting the services.

Create a local `.env` file based on `.env.example` if the example file is provided.

Do not commit `.env` or real credentials to GitHub.

### Start Infrastructure Services

Start the infrastructure containers:

```bash
docker compose up -d
```

The Docker Compose configuration provides:

- SQL Server
- MongoDB
- PostgreSQL
- RabbitMQ

### Restore and Build

```bash
dotnet restore swiftlite.slnx
dotnet build swiftlite.slnx
```

### Run Tests

```bash
dotnet test swiftlite.slnx
```

### Run the Microservices

Run each API project in a separate terminal:

**1. Trip Service**

```bash
dotnet run --project src/TripService/SwiftLite.TripService.Api
```

**2. Matching & Pricing Service**

```bash
dotnet run --project src/MatchingPricingService/SwiftLite.MatchingPricing.Api
```

**3. Payment Service**

```bash
dotnet run --project src/PaymentService/SwiftLite.Payment.Api
```

**4. API Gateway**

```bash
dotnet run --project src/ApiGateway/SwiftLite.ApiGateway
```

Make sure the database connection strings, RabbitMQ settings, and service URLs are configured correctly before running the applications.

## 7. Service Endpoints

The following HTTP ports are configured in the development launch settings:

| Service | Base URL |
|---|---|
| API Gateway | `http://localhost:5114` |
| Trip Service | `http://localhost:5008` |
| Matching & Pricing Service | `http://localhost:5005` |
| Payment Service | `http://localhost:5099` |

Swagger documentation is available at:

- Trip Service: `http://localhost:5008/swagger`
- Matching & Pricing Service: `http://localhost:5005/swagger`
- Payment Service: `http://localhost:5099/swagger`

The API Gateway routes requests to the corresponding services.

## 8. Project Structure

```text
swiftlite/
├── src/
│   ├── ApiGateway/
│   │   └── SwiftLite.ApiGateway/
│   │
│   ├── MatchingPricingService/
│   │   ├── SwiftLite.MatchingPricing.Api/
│   │   ├── SwiftLite.MatchingPricing.Application/
│   │   ├── SwiftLite.MatchingPricing.Domain/
│   │   └── SwiftLite.MatchingPricing.Infrastructure/
│   │
│   ├── PaymentService/
│   │   ├── SwiftLite.Payment.Api/
│   │   ├── SwiftLite.Payment.Application/
│   │   ├── SwiftLite.Payment.Domain/
│   │   └── SwiftLite.Payment.Infrastructure/
│   │
│   └── TripService/
│       ├── SwiftLite.TripService.Api/
│       ├── SwiftLite.TripService.Application/
│       ├── SwiftLite.TripService.Domain/
│       └── SwiftLite.TripService.Infrastructure/
│
├── tests/
│
├── docker-compose.yml
├── swiftlite.slnx
└── README.md
```

The services use a layered structure to separate API, application logic, domain logic, and infrastructure concerns.

## 9. Architecture Patterns

The project incorporates several architectural patterns and techniques:

- **Microservices Architecture** – Separates core business capabilities into independent services.
- **API Gateway Pattern** – Provides a unified entry point and request routing.
- **Repository Pattern** – Separates data access from business logic.
- **Strategy Pattern** – Supports interchangeable pricing strategies.
- **Factory Pattern** – Creates the appropriate pricing strategy.
- **Outbox Pattern** – Stores outgoing events reliably before publishing them.
- **Event-Driven Architecture** – Uses RabbitMQ for asynchronous communication.
- **Idempotency** – Helps prevent duplicate payment processing.

## 10. Future Improvements

Potential improvements include:

- Integrating a real payment gateway.
- Adding authentication and authorization.
- Improving observability with centralized logging and distributed tracing.
- Enhancing driver matching and rejection handling.
- Adding more integration and end-to-end tests.
- Implementing automated deployment pipelines.

## 11. Author

**Project:** SwiftLite – Microservices Ride-Hailing System

**Course:** Software Architecture

**University:** Saigon University (SGU)

**GitHub Repository:**  
https://github.com/tranphuthien1509-prog/swiftlite

---

*Developed for educational and academic purposes.*