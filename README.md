# E-commerce Microservices System (.NET + RabbitMQ + Docker)

## Overview

This project demonstrates a **production-style microservices architecture** using **ASP.NET Core (.NET 8)** with **event-driven communication** via RabbitMQ and **Dockerized deployment**.

---

## Architecture

```text
Client → Order Service → RabbitMQ → Inventory Service
                ↓
           PostgreSQL
```

---

## Screenshots

### Swagger API

![Swagger](README-assets/swagger.png)

### RabbitMQ Dashboard

![RabbitMQ](README-assets/rabbitmq.png)

### Docker Containers

![Docker](README-assets/docker.png)

---

## Tech Stack

* ASP.NET Core (.NET 8)
* Entity Framework Core
* PostgreSQL
* RabbitMQ
* Docker & Docker Compose
* Clean Architecture

---

## System Flow

1. User creates an order via API
2. Order Service saves order in DB
3. Event published to RabbitMQ
4. Inventory Service consumes event
5. Inventory updated asynchronously

---

## Microservices

### Order Service

* REST API
* Publishes events
* Stores order data

### Inventory Service

* Background consumer
* Updates stock
* Maintains product inventory

---

## Run the Project

```bash
docker compose up --build
```

---

## Access

| Service     | URL                           |
| ----------- | ----------------------------- |
| Order API   | http://localhost:5001/swagger |
| RabbitMQ UI | http://localhost:15672        |

Login:

```
guest / guest
```

---

## Sample Request

```json
{
  "productName": "Laptop",
  "quantity": 1
}
```

---

## Features

* ✔ Microservices architecture
* ✔ Event-driven communication
* ✔ Dockerized setup
* ✔ PostgreSQL integration
* ✔ Clean architecture
* ✔ Auto DB migrations
* ✔ Resilient service startup (retry logic)

---

## Future Improvements

### Authentication & Authorization

* JWT-based auth
* Role-based access

### Resilience

* Retry policies (Polly)
* Circuit breaker
* Dead-letter queues

### Caching

* Redis integration

---

## Author

**Anmol Yadav**
M.Tech (CSE), IIT Kharagpur
Ex-Amazon SDE

---
