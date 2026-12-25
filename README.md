# ECommerce Dashboard

An ASP.NET Core API that calculates store statistics, and an MVC admin page that displays them.

[![CI](https://github.com/engkhalildahood/ECommerce-API/actions/workflows/ci.yml/badge.svg)](https://github.com/engkhalildahood/ECommerce-API/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-6D4D60)
![SQL Server](https://img.shields.io/badge/SQL_Server-A3663F)

## What it shows

- Total sales from completed orders
- Total number of orders
- Number of products that are low in stock (fewer than 20 units)
- The five best-selling products by units sold, drawn with Chart.js

Every number is calculated from the database, which is created with sample products and orders on the first run. Only completed orders count as sales.

## Architecture

| Project | Responsibility |
|---|---|
| `ECommerce.Domain` | `Product`, `Order` and `OrderItem` entities |
| `ECommerce.Application` | `IDashboardService` and `DashboardStatsDto` |
| `ECommerce.Persistence` | `ApplicationDbContext`, sample data and `DashboardService` |
| `ECommerce.API` | The statistics endpoint, Swagger and CORS |
| `ECommerce.Web` | The admin dashboard page (Arabic interface) |
| `ECommerce.Tests` | xUnit tests for the statistics |

## Endpoint

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/dashboard/stats` | Sales, orders, low-stock count and best sellers |

## Getting started

You need the .NET 10 SDK and SQL Server LocalDB.

1. Clone the repository:
   ```bash
   git clone https://github.com/engkhalildahood/ECommerce-API.git
   cd ECommerce-API
   ```
2. Update the connection string in `ECommerce.API/appsettings.json` if needed.
3. Start the API:
   ```bash
   dotnet run --project ECommerce.API --launch-profile http
   ```
4. In a second terminal, start the dashboard:
   ```bash
   dotnet run --project ECommerce.Web --launch-profile http
   ```

Swagger opens at `http://localhost:5042/swagger` and the dashboard at `http://localhost:5056`.

## Tests

```bash
dotnet test ECommerce.Tests
```

On every push and pull request, GitHub Actions builds the solution, runs the tests, then starts the API against a real SQL Server and checks the response.
