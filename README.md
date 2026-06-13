Unit Conversion API

Overview

This project is an ASP.NET Core Web API that converts numerical values between different units of measurement.

Supported conversion categories:

- Length
  - Meter ↔ Foot
- Temperature
  - Celsius ↔ Fahrenheit
- Weight / Mass
  - Kilogram ↔ Pound

The API exposes a REST endpoint that accepts a value, source unit, and target unit, then returns the converted result.

---

Technology Stack

- .NET 8
- ASP.NET Core Web API
- Swagger / OpenAPI

---

Project Structure

Controllers/
Converters/
Middleware/
Models/
Services/
Program.cs

Design Approach

The solution uses a converter-based design where each conversion category is implemented separately.

Benefits:

- Easy to maintain
- Easy to add new conversion types
- Supports future expansion to additional units and categories

---

Running the Application

Prerequisites

- .NET 8 SDK

Verify installation:

dotnet --version

Build

dotnet build

Run

dotnet run

Swagger

After starting the application, open:

https://localhost:{port}/swagger

The port number may vary depending on your local environment.

---

API Endpoint

Convert Units

POST

/api/conversions

Sample Request

{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}

Sample Response

{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.0839895013123
}

---

Error Handling

The API validates conversion requests and returns appropriate error responses for unsupported or invalid conversions.

Example:

{
  "error": "Unsupported conversion from meter to celsius."
}

---

Design Decisions and Trade-Offs

- Conversion factors are hardcoded as permitted by the challenge requirements.
- The solution is structured to support future expansion to hundreds of units and conversion categories.
- A service layer and converter abstraction were introduced to keep responsibilities separated and improve maintainability.
- Swagger is included to simplify API testing and documentation.