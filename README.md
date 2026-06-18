# Unit Conversion API

A RESTful ASP.NET Core Web API for converting values between different units of measurement.

## Features

Supports conversion for:

### Length

* Meter → Feet
* Feet → Meter

### Weight

* Kilogram → Pound
* Pound → Kilogram

### Temperature

* Celsius → Fahrenheit
* Fahrenheit → Celsius

## Architecture

The project follows a layered architecture:

* Controllers
* Services
* Repositories
* Middleware
* Models
* Dependency Injection

This structure makes the solution easy to maintain and extend with additional conversion types in the future.

## Technologies Used

* ASP.NET Core 10
* C#
* Swagger / OpenAPI
* Repository Pattern
* Service Layer Pattern
* Dependency Injection

## Project Structure

```text
UnitConversionAPI
│
├── Controllers
├── Models
│   ├── Requests
│   └── Responses
├── Repositories
│   └── Interfaces
├── Services
│   └── Interfaces
├── Middleware
├── Extensions
├── Constants
├── Program.cs
└── appsettings.json
```

## Running the Application

### Prerequisites

* .NET 10 SDK
* Visual Studio 2026 or later

### Steps

1. Clone the repository

```bash
git clone <repository-url>
```

2. Navigate to the project folder

```bash
cd UnitConversionAPI
```

3. Run the application

```bash
dotnet run
```

4. Open Swagger

```text
https://localhost:<port>/swagger
```

## API Endpoint

### Convert Units

```http
POST /api/Conversion/convert
```

### Sample Request

```json
{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Feet",
  "value": 10
}
```

### Sample Response

```json
{
  "originalValue": 10,
  "convertedValue": 32.8084,
  "fromUnit": "Meter",
  "toUnit": "Feet"
}
```

## Validation

The API validates incoming requests and returns appropriate HTTP 400 responses when required fields are missing or invalid.

## Design Decisions

* Conversion factors are currently hardcoded as per assignment requirements.
* Repository Pattern is used to isolate data access concerns.
* Service Layer handles business logic.
* Global Exception Middleware provides centralized error handling.
* The architecture is designed to support future expansion to hundreds of conversion types and units.

## Future Improvements

* Database support
* Dynamic conversion management
* Unit testing
* Authentication and authorization
* Logging and monitoring
