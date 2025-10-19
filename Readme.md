# Aspire .NET Core Project

## Installation

**Clone the repository**

```powershell
git clone https://github.com/victornovik/GameStoreAspire.git
```

**Install Aspire**

Add Aspire project templates

```powershell
dotnet new install Aspire.ProjectTemplates
dotnet new list
```

Add Aspire CLI

```powershell
dotnet tool install -g Aspire.Cli
```

Add Aspire PostgreSQL EFCore Hosting integration to GameStore.AppHost

```powershell
dotnet add package Aspire.Hosting.PostgreSQL
```

Add Aspire PostgreSQL EFCore Client integration to GameStore.Api

```powershell
dotnet add package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL
```

Add initial migrations to GameStore.Api

```powershell
dotnet ef migrations add InitialCreate -o Data\Migrations
```

Add Aspire Redis Hosting integration to GameStore.AppHost

```powershell
dotnet add package Aspire.Hosting.Redis
```

Add Aspire Redis Client integration to GameStore.Api

```powershell
dotnet add package Aspire.StackExchange.Redis.DistributedCaching
```

Run Aspire

```powershell
aspire run
```
