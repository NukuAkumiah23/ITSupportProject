# Internal IT Support & Asset Request API

## Project Overview

An ASP.NET Core Web API for managing internal IT support requests. Staff can submit tickets for hardware, software, access and other IT-related issues.

## Technology Stack

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- xUnit

## Main Features

- Create support tickets.
- Retrieve all support tickets.
- Retrieve a ticket by ID.
- Filter tickets by status and priority.
- Update ticket status.
- Validate ticket information.
- Enforce permitted status transitions.
- Check API and database health.

## Ticket Categories
- Hardware
- Software
- Access
- Other

## Ticket Priorities
- Low
- Medium
- High

## Ticket Statuses
- Open
- InProgress
- Resolved
- Closed

## Status Transition Rules

| Current Status | Allowed Next Status |
|---|---|
| Open | InProgress, Closed |
| InProgress | Resolved, Open |
| Resolved | Closed, InProgress |
| Closed | No further transitions |

Invalid transitions return HTTP 409 Conflict.

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | /api/tickets | Create a ticket |
| GET | /api/tickets | Retrieve all tickets |
| GET | /api/tickets/{id} | Retrieve a ticket by ID |
| PATCH | /api/tickets/{id}/status | Update ticket status |
| GET | /health | Check API and database health |

## Filtering Tickets

The API supports optional filters:
- ?status=Open
- ?priority=High
- ?status=Open&priority=High

## Example Create Ticket Request

The API accepts numeric enum values in JSON requests.

Category: 1 = Hardware, 2 = Software, 3 = Access, 4 = Other.
Priority: 1 = Low, 2 = Medium, 3 = High.

## Database Configuration

The application uses Microsoft SQL Server with Entity Framework Core.

Database name: ITSupportDB

Default connection string:

Server=localhost;Database=ITSupportDB;Trusted_Connection=True;TrustServerCertificate=True;

The connection string is configured in appsettings.json.

## Database Migrations

Run this command from the solution root to apply migrations:

dotnet ef database update --project .\ITSupportAPI

## Running the Application

Ensure SQL Server is running before starting the API.

Run these commands from the solution root:

dotnet restore .\ITSupportAPI.slnx
dotnet build .\ITSupportAPI.slnx
dotnet run --project .\ITSupportAPI

## Automated Testing

Run all xUnit tests using:

dotnet test .\ITSupportAPI.slnx

### Latest Verified Test Results
- Total tests: 13
- Passed: 13
- Failed: 0
- Skipped: 0

## HTTP Error Responses

- 200 OK: Successful request.
- 201 Created: Ticket successfully created.
- 400 Bad Request: Invalid request or validation failure.
- 404 Not Found: Ticket does not exist.
- 409 Conflict: Invalid status transition.
- 503 Service Unavailable: Database health check failure.

## Logging

The application uses ILogger to record ticket creation and status changes without logging requester email addresses.

## Database Provider Note

This implementation currently uses SQL Server. The original assignment specified SQLite. Confirm that SQL Server is acceptable for assessment before submission.
