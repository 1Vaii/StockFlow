# StockFlow

StockFlow is a portfolio project for learning professional backend development with C#, .NET 10, ASP.NET Core Web API, EF Core, SQL Server, and WPF.

## Goal

The goal is to build a multi-user inventory and warehouse management system with a WPF desktop client and a REST API backend.

The WPF client does not connect directly to the database. It communicates with the backend through HTTP API calls.

## Planned Tech Stack

- C#
- .NET 10
- WPF
- MVVM
- CommunityToolkit.Mvvm
- ASP.NET Core Web API
- EF Core
- SQL Server
- xUnit
- Docker Compose
- GitHub Actions
- JetBrains Rider

## MVP Features

- Login
- Product management
- Category management
- Warehouse management
- Storage location management
- Stock overview
- Stock in
- Stock out
- Stock transfer
- Stock adjustment
- Movement history
- Low-stock report
- Role-based permissions
- Optimistic concurrency for stock updates

## Architecture

```text
WPF Desktop Client
        ↓ HTTP/REST
ASP.NET Core Web API
        ↓ EF Core
SQL Server
```
