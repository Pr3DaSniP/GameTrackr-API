# GameTrackr.API

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- A database (e.g., SQL Server, PostgreSQL) configured in `appsettings.json`

## Installation

1. Clone the repository:

   ```
   git clone https://github.com/Pr3DaSniP/GameTrackr-API.git
   ```

2. Restore dependencies:

   ```
   dotnet restore
   ```

3. Configure the development settings:
   - Copy `appsettings.Development.json.example` to `appsettings.Development.json`

   ```
   cp appsettings.Development.json.example appsettings.Development.json
   ```

   - Update the credentials in `appsettings.Development.json` to match your configuration.
     IGDB API credentials can be obtained from [IGDB Developer Portal](https://api.igdb.com/).
     JWT secret key can be any random string.

   ```
   [Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Maximum 256 }))
   ```

4. Accept the certificate for HTTPS development:
   ```
   dotnet dev-certs https --trust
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

3. (Optional) Seed the database
   - Create a new account by sending a POST request to `/auth/register` with the following JSON body:

   ```json
   {
     "username": "testuser",
     "email": "testuser@example.com",
     "password": "Password123!"
   }
   ```

   - Run the `seed-games.ps1` script to populate the database with initial game data.

## Running the Application

1. Run the API:
   ```
   dotnet run
   ```

The application will start on `https://localhost:<PORT>` (as configured).

## Additional Notes

- Ensure your database connection string is set in `appsettings.json`.
- For development, use `dotnet watch run` to auto-restart on changes.
