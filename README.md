# GameTrackr.API

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- A database (e.g., SQL Server, PostgreSQL) configured in `appsettings.json`

## Installation

1. Clone the repository:

   ```
   git clone https://github.com/Pr3DaSniP/GameTrackr-API.git
   cd GameTrackr.API
   ```

2. Restore dependencies:

   ```
   dotnet restore
   ```

3. Build the project:
   ```
   dotnet build
   ```

## Database Setup

1. Install Entity Framework Core tools (if not already installed globally):

   ```
   dotnet tool install --global dotnet-ef
   ```

2. Generate and apply migrations:
   - If migration files already exist in the repository after being created on another PC, you can simply run:
   ```
   dotnet ef database update
   ```

   - If you need to create or modify a migration locally, first add a new migration then update the database:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

## Running the Application

1. Run the API:
   ```
   dotnet run
   ```

The application will start on `https://localhost:<PORT>` (as configured).

## Additional Notes

- Ensure your database connection string is set in `appsettings.json`.
- For development, use `dotnet watch run` to auto-restart on changes.
