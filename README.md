# MicroServices Practicing Project

A microservices architecture implementing DDD, CQRS, Event Sourcing, and RabbitMQ messaging with Inbox/Outbox patterns.

## Architecture

### Services
- **Product Service** (Port 5001) - Manages product catalog
- **Order Service** (Port 5002) - Manages customer orders
- **API Gateway** (Port 5000) - Ocelot-based gateway with JWT authentication

### Patterns Implemented
- **DDD (Domain-Driven Design)** - Aggregate roots, value objects, domain events
- **CQRS** - Separate read/write models
- **Event Sourcing** - Events stored as source of truth
- **Inbox Pattern** - Deduplication of incoming messages
- **Outbox Pattern** - Reliable event publishing

### Infrastructure
- **Database**: MySQL (separate databases per service)
- **Message Broker**: RabbitMQ
- **Frontend**: Angular 19

## Project Structure

```
MicroService - Practicing/
├── MicroServices/
│   ├── SharedKernel/           # Common abstractions
│   ├── ProductService/         # Product bounded context
│   ├── OrderService/           # Order bounded context
│   └── APIGateway/             # Ocelot API Gateway
├── Frontend/                   # Angular frontend
└── docker-compose.yml          # Infrastructure setup
```

## Getting Started

### Prerequisites
- .NET 9 SDK
- Node.js 18+
- Docker & Docker Compose
- Angular CLI

### 1. Start Infrastructure
```bash
docker-compose up -d
```

### 2. Run Services
```bash
# Terminal 1 - Product Service
cd MicroServices/ProductService
dotnet run

# Terminal 2 - Order Service
cd MicroServices/OrderService
dotnet run

# Terminal 3 - API Gateway
cd MicroServices/APIGateway
dotnet run
```

### 3. Run Frontend
```bash
cd Frontend/frontend
npm install
ng serve
```

### 4. Access Services
- **Frontend**: http://localhost:4200
- **API Gateway**: http://localhost:5000
- **Product Service**: http://localhost:5001
- **Order Service**: http://localhost:5002
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

## API Endpoints

### Products (via Gateway)
- `GET /api/products` - List all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `PUT /api/products/{id}/stock` - Update stock
- `DELETE /api/products/{id}` - Deactivate product

### Orders (via Gateway)
- `GET /api/orders` - List all orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create order
- `PUT /api/orders/{id}/confirm` - Confirm order
- `PUT /api/orders/{id}/ship` - Ship order
- `PUT /api/orders/{id}/deliver` - Deliver order
- `PUT /api/orders/{id}/cancel` - Cancel order

## Event Flow

1. **Command** → Service creates domain event
2. **Event** → Stored in Outbox table
3. **Background Job** → Publishes to RabbitMQ
4. **Consumer** → Receives event, updates Inbox
5. **Read Model** → Updated with deduplication

## Database Schema

### Product Service DB
- `ProductReadModels` - CQRS read model
- `StoredEvents` - Event store
- `OutboxMessages` - Outbox pattern
- `InboxMessages` - Inbox pattern

### Order Service DB
- `OrderReadModels` - CQRS read model
- `OrderItemReadModels` - Order items read model
- `StoredEvents` - Event store
- `OutboxMessages` - Outbox pattern
- `InboxMessages` - Inbox pattern
