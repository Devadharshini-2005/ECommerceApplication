# Testing Guide

## 1. Overview

This document explains how to build and test the E-Commerce Application.

Testing covers backend automated tests, API functionality, and frontend behavior.

## 2. Backend Build

Open PowerShell in the project root:

```powershell
cd D:\ECommerceApplication
```

Build the solution:

```powershell
dotnet build Backend\ECommerceApplication.sln
```

Check the build output for compilation errors and warnings.

## 3. Run Automated Tests

Execute the test project through the solution:

```powershell
dotnet test Backend\ECommerceApplication.sln
```

This command builds the solution and runs the tests included in the test projects.

### Test Project

Location:

```text
Backend/ECommerce.Tests/
```

The test project contains service-level tests for application functionality.

Review the test classes to identify the individual test cases and their assertions.

## 4. Backend API Testing

Start the backend:

```powershell
dotnet run --project Backend\ECommerce.Api
```

Use the listening URL displayed in the terminal.

If Swagger is enabled, open the Swagger UI to test the API endpoints.

### Category API Test Scenarios

| Operation | Test Scenario |
|---|---|
| GET | Retrieve category records |
| GET by ID | Retrieve an existing category |
| POST | Create a category with valid input |
| PUT | Update an existing category |
| DELETE | Delete an existing category |

### Product API Test Scenarios

| Operation | Test Scenario |
|---|---|
| GET | Retrieve product records |
| GET by ID | Retrieve an existing product |
| POST | Create a product with valid input and an existing category |
| PUT | Update an existing product |
| DELETE | Delete an existing product |

Also verify invalid IDs, invalid request data, and missing related records where applicable.

## 5. Frontend Testing

Navigate to the Angular project:

```powershell
cd D:\ECommerceApplication\Frontend\ecommerce-ui
```

Install dependencies:

```powershell
npm install
```

Start the Angular development server:

```powershell
ng serve
```

Open:

```text
http://localhost:4200
```

### Homepage Checks

- Verify that the homepage loads.
- Verify the navigation menu.
- Verify the category cards and promotional sections.
- Verify the navigation links.

### Category Page Checks

- Verify category records are displayed.
- Verify category creation.
- Verify category updates.
- Verify category deletion.

### Product Page Checks

- Verify product records are displayed.
- Verify product creation.
- Verify product updates.
- Verify product deletion.

## 6. Integration Checks

Ensure that:

- The backend API is running.
- The frontend API service uses the correct backend URL.
- SQL Server is available.
- The database connection is configured correctly.
- API requests complete successfully.
- Updated data is reflected in the frontend.

## 7. Test Results

Record actual results after executing the tests.

| Test Area | Status |
|---|---|
| Backend build | Pending verification |
| Automated tests | Pending verification |
| Category APIs | Pending verification |
| Product APIs | Pending verification |
| Angular frontend | Pending verification |
| Frontend-backend integration | Pending verification |

Update this table based on actual test execution results.
