# ECommerce Dashboard

An ASP.NET Core API that calculates store statistics, and an MVC admin page that displays them.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-6D4D60)
![SQL Server](https://img.shields.io/badge/SQL_Server-A3663F)

## What it shows

- Total sales from completed orders
- Total number of orders
- Number of products that are low in stock (fewer than 20 units)
- A product chart, drawn with Chart.js

The database is created with sample products and orders on the first run. The sales counts in the chart are placeholder values for now.

## Architecture

| Project | Responsibility |
|---|---|
| `ECommerce.Domain` | `Product` and `Order` entities |
| `ECommerce.Application` | `DashboardStatsDto` |
| `ECommerce.Persistence` | `ApplicationDbContext`, sample data and `DashboardService` |
| `ECommerce.API` | The statistics endpoint, Swagger and CORS |
| `ECommerce.Web` | The admin dashboard page (Arabic interface) |

## Endpoint

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/dashboard/stats` | Sales, orders, low-stock count and chart data |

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
