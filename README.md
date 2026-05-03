# 🛒 Asp.Net Core E-Commerce Platform

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework](https://img.shields.io/badge/EF%20Core-8.0-7C4DFF?logo=EntityFramework)](https://docs.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/en-us/sql-server/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

<div align="center">
  
![E-Commerce API](https://img.shields.io/badge/API-RESTful-brightgreen)
![Architecture](https://img.shields.io/badge/Architecture-Clean-blue)
![Auth](https://img.shields.io/badge/Auth-JWT-orange)
![Status](https://img.shields.io/badge/status-Production%20Ready-success)

</div>

## 📋 **نظرة عامة**

منصة تجارة إلكترونية متكاملة تم بناؤها باستخدام **ASP.NET Core 8** و **Clean Architecture**، تتبع أفضل الممارسات في تصميم وبناء الـAPIs، مع تركيز كامل على مبادئ **SOLID**، **فصل المسؤوليات**، و **قابلية الصيانة والتوسع**.

> الهدف من هذا المشروع هو تقديم نموذج عملي لمشروع **خط الإنتاج (Production-Ready)** يمكن استخدامه كأساس لتطبيقات التجارة الإلكترونية أو المتاجر الإلكترونية.

---

## 🏗️ **بنية المشروع (Clean Architecture)**

```mermaid
graph TD
    subgraph "Domain Layer (Core)"
        A[Entities<br/>Product, Order, User...]
        B[Enums<br/>OrderStatus, UserRole]
        C[Interfaces<br/>IGenericRepository]
    end

    subgraph "Application Layer"
        D[DTOs<br/>ProductDto, OrderDto...]
        E[Services<br/>IProductService, IOrderService]
    end

    subgraph "Infrastructure Layer"
        F[DbContext<br/>AppDbContext]
        G[Repositories<br/>ProductRepository, OrderRepository]
        H[Migrations]
    end

    subgraph "API Layer (Presentation)"
        I[Controllers<br/>ProductsController, OrdersController]
        J[Middlewares]
        K[Program.cs]
    end

    A --> D
    B --> D
    C --> G
    D --> I
    E --> G
    G --> F
    F --> H
    I --> E
