# Product Management Assessment

A full-stack product management application built with **ASP.NET Core Web API**, **Angular**, and **SQLite**.

## Requirements

Make sure the following tools are installed:

- [.NET SDK 11](https://dotnet.microsoft.com/download)
- [Node.js and npm](https://nodejs.org/)
- [Angular CLI](https://angular.dev/tools/cli)

## Running the Application

### 1. Backend – ASP.NET Core API

Open a terminal and navigate to the backend project directory (the directory containing the `.csproj` file).

```bash
cd HugoZeissAssessment
```

Restore dependencies:

```bash
dotnet restore
```

Apply database migrations:

```bash
dotnet ef database update
```

If the Entity Framework CLI is not installed, install it with:

```bash
dotnet tool install --global dotnet-ef
```

Start the API:

```bash
dotnet run
```

The API will start at the URL displayed in the terminal.

### 2. Frontend – Angular

Open a separate terminal and navigate to the Angular project directory (the directory containing `package.json`).

```bash
cd HugoZeissAssessment.Client
```

Install dependencies:

```bash
npm install
```

Start the Angular development server:

```bash
ng serve
```

Open the application in your browser:

http://localhost:4200

## Database

The application currently uses **SQLite**. Entity Framework Core migrations are used to create and update the database schema.

### SQL Server – Production Considerations

For a production environment using **Microsoft SQL Server**, I would replace the SQLite provider with `Microsoft.EntityFrameworkCore.SqlServer` and configure the SQL Server connection string.

For product ID generation, I would use a SQL Server **SEQUENCE**, configured through the EF Core model and created automatically by an Entity Framework Core Code First migration.

The sequence configuration in `AppDbContext` would be:

```csharp
modelBuilder.HasSequence<int>("ProductIdSequence", "dbo")
    .StartsAt(100000)
    .IncrementsBy(1)
    .HasMin(100000)
    .HasMax(999999);

modelBuilder.Entity<Product>()
    .Property(p => p.Id)
    .HasDefaultValueSql("NEXT VALUE FOR dbo.ProductIdSequence");
```

After configuring the model, I would generate and apply a migration:

```bash
dotnet ef migrations add AddProductIdSequence
dotnet ef database update
```

The Product entity's ID column would use the sequence as its default value, allowing SQL Server to generate identifiers automatically during inserts.

Because the sequence is managed by the central SQL Server database, multiple application instances can request identifiers concurrently without generating duplicates or relying on application-level counters.