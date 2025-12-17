# Kafka Example with .NET Microservices

This repository demonstrates a **real-world event-driven microservices architecture** using **Apache Kafka** and **.NET Core**.  
It shows how independent microservices communicate **asynchronously** using Kafka as a message broker.

---

## 📌 Architecture Overview

Client (Swagger / API)
|
v
OrderService (.NET Web API)
|
v
Kafka Topic (order-created)
|
v
EmailService (.NET Worker Service)


### Services
- **OrderService** – Publishes order-created events to Kafka
- **EmailService** – Subscribes to Kafka topic and processes events
- **Kafka & Zookeeper** – Running via Docker Compose

---

## 🚀 Tech Stack

- .NET 6 / .NET 7
- Apache Kafka
- Confluent.Kafka
- Docker & Docker Compose
- Swagger / OpenAPI

---

## 📂 Project Structure
Kafka-example1
│
├── OrderService
│ ├── Controllers
│ ├── Services
│ ├── Models
│ └── Program.cs
│
├── EmailService
│ ├── Services
│ └── Program.cs
│
├── docker-compose.yml
└── README.md


---

## 🐳 Start Kafka Using Docker

Make sure **Docker Desktop** is running.

Start Kafka and Zookeeper:

```bash
docker-compose up -d 
```
Verify containers:
```bash
docker ps
```

Kafka will be available at:
```bash
localhost:29092
```
📦 Install Required NuGet Packages

Run the following command in both OrderService and EmailService:
```bash
dotnet add package Confluent.Kafka
```

▶️ Run the Applications
Run OrderService
```bash
cd OrderService
dotnet run
```

Run EmailService
```bash
cd EmailService
dotnet run
```






