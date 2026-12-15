# GameTrackr API

REST API of [GameTrackr](https://github.com/Pr3DaSniP/GameTrackr), a video game library tracker. It handles user accounts, each user's personal library, game search through IGDB and Steam import.

> **To run the whole app** (API, client and database) with a single command, use the main repository: [GameTrackr](https://github.com/Pr3DaSniP/GameTrackr). This README focuses on the API configuration and development.

## Tech stack

- ASP.NET Core (.NET 10), REST controllers
- Entity Framework Core with PostgreSQL (Npgsql), migrations applied at startup
- JWT authentication, token stored in an `HttpOnly` cookie
- FluentValidation, BCrypt (password hashing)
- IGDB (via Twitch) for games, Steam Web API for the import
- In-memory cache for external calls
- Docker (see the `Dockerfile`)

## Configuration

The API needs several configuration values. In development they are set with .NET *user secrets* or an `appsettings.Development.json` file. With Docker they are passed as environment variables.

| Configuration key | Environment variable | Purpose |
| --- | --- | --- |
| `ConnectionStrings:Default` | `ConnectionStrings__Default` | PostgreSQL connection |
| `Jwt:Issuer` | `Jwt__Issuer` | Token issuer (any value) |
| `Jwt:Audience` | `Jwt__Audience` | Token audience (any value) |
| `Jwt:Secret` | `Jwt__Secret` | Signing key, 32 characters minimum |
| `Jwt:ExpirationDays` | `Jwt__ExpirationDays` | How long a login stays valid, in days |
| `Igdb:ClientId` | `Igdb__ClientId` | Twitch application client ID |
| `Igdb:ClientSecret` | `Igdb__ClientSecret` | Twitch application client secret |
| `Steam:ApiKey` | `Steam__ApiKey` | Steam Web API key |

In environment variables, a double underscore (`__`) replaces the `:`.

## Obtaining the credentials

### 1. JWT key (`Jwt:Secret`)

There is nothing to request from a service: you generate a long random string yourself. `Jwt:Issuer` and `Jwt:Audience` can be any text (for example `GameTrackr`), as long as it is the same everywhere. `Jwt:ExpirationDays` is a number, for example `7`.

To generate the secret:

```powershell
# PowerShell
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
[Convert]::ToBase64String($b)
```

```bash
# Linux, macOS, Git Bash
openssl rand -base64 48
```

Keep this secret private: anyone who knows it can forge login tokens. If you change it, all users will have to log in again.

### 2. IGDB credentials (`Igdb:ClientId` and `Igdb:ClientSecret`)

IGDB is run by Twitch, so you need a Twitch application.

1. Create an account on [twitch.tv](https://www.twitch.tv) if you do not have one, and **enable two-factor authentication** (Settings, Security and Privacy). Twitch requires it to register an application.
2. Open the [Twitch Developers console](https://dev.twitch.tv/console) and click **Register Your Application**.
3. Fill in the form:
   - **Name**: a unique name, for example `gametrackr-personal`
   - **OAuth Redirect URLs**: `http://localhost`
   - **Category**: *Application Integration* (or *Website Integration*)
   - **Client Type**: *Confidential*
4. Submit, then click **Manage** next to your application.
5. Copy the **Client ID**: this is `Igdb:ClientId`. It stays visible on this page at any time.
6. Click **New Secret** and copy the **Client Secret**: this is `Igdb:ClientSecret`. **It is only shown once.** If you lose it, generate a new one, which invalidates the old one.

More details in the [IGDB documentation](https://api-docs.igdb.com/#account-creation). The API exchanges these two values for a Twitch access token and renews it automatically.

### 3. Steam API key (`Steam:ApiKey`)

1. Log in at [steamcommunity.com/dev/apikey](https://steamcommunity.com/dev/apikey) with your Steam account.
2. Your account must not be "limited": Steam usually requires at least $5 (or the equivalent) spent on the account.
3. In the **Domain Name** field you can enter `localhost`, then accept the terms of use and click **Register**.
4. The key is displayed on the page: this is `Steam:ApiKey`. You can come back to the same page to see it again, or revoke it and create a new one.

For the import to work, the Steam profile you want to import must have its **game details set to public** (Steam, Profile, Edit Profile, Privacy Settings). The API also needs the account's **SteamID64**, a 17-digit number. You can find it in the profile URL if it looks like `steamcommunity.com/profiles/7656...`, or by entering the profile on [steamid.io](https://steamid.io).

> These interfaces may change. If a label differs, the official documentation of [Twitch](https://dev.twitch.tv/docs/authentication/register-app/) and [Steam](https://steamcommunity.com/dev) is the reference.

### Never commit your credentials

None of these values should end up in Git. If one of them was pushed by mistake, generate a new one (Twitch secret, Steam key, new `Jwt:Secret`): removing it from a commit is not enough, it stays in the history.

## Run with Docker

The simplest way is to use the [main repository](https://github.com/Pr3DaSniP/GameTrackr). Copy `.env.example` to `.env`, paste the values obtained above, then run:

```bash
docker compose up --build
```

## Local development (without Docker)

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A local PostgreSQL instance (a container is the easiest option)

### 1. Start PostgreSQL

```bash
docker run --name gametrackr-db -d -p 5432:5432 \
  -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=gametrackr postgres:17
```

The default connection string in `appsettings.json` matches this command.

### 2. Set the credentials

The project uses .NET *user secrets*, which store the values outside the repository, in your user profile:

```bash
dotnet user-secrets set "Jwt:Issuer" "GameTrackr"
dotnet user-secrets set "Jwt:Audience" "GameTrackr"
dotnet user-secrets set "Jwt:Secret" "<your secret, 32 characters minimum>"
dotnet user-secrets set "Jwt:ExpirationDays" "7"
dotnet user-secrets set "Igdb:ClientId" "<your Twitch client ID>"
dotnet user-secrets set "Igdb:ClientSecret" "<your Twitch client secret>"
dotnet user-secrets set "Steam:ApiKey" "<your Steam key>"
```

Alternatively, copy `appsettings.Development.json.example` to `appsettings.Development.json` (ignored by Git) and fill in the same values.

### 3. Trust the HTTPS development certificate

Once, so that the browser accepts `https://localhost` (the authentication cookie is `Secure`):

```bash
dotnet dev-certs https --trust
```

### 4. Run the API

```bash
dotnet run
```

To restart automatically on every code change, use `dotnet watch run` instead.

Migrations are applied automatically at startup. In development, a Swagger UI lets you try the routes from the browser. The listening addresses are defined in `Properties/launchSettings.json`.

## Database and migrations

After changing a model:

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef migrations add MigrationName
```

The command needs `ConnectionStrings:Default` to build the context (it does not connect to the database). The migration is then applied the next time the API starts.

## Authentication

- `POST /auth/register` creates an account, `POST /auth/login` opens a session, `POST /auth/logout` closes it.
- The JWT is stored in an `auth_token` cookie (`HttpOnly`, `Secure`, `SameSite=Strict`). Because the cookie is `Secure`, an online deployment must use HTTPS.
- Protected routes read this cookie.

## Demo data

The PowerShell script [`Requests/seed-games.ps1`](Requests/seed-games.ps1) adds 25 games to an account.

1. First create the account by sending a `POST /auth/register` request (for example with the `.http` file in the `Requests/` folder):

   ```json
   {
     "username": "testuser",
     "email": "test@example.com",
     "password": "Password123!"
   }
   ```

   These are the email and password the script uses by default. If you pick other values, change `$email` and `$password` at the top of the script.

2. Run the script with the app started:

   ```powershell
   .\Requests\seed-games.ps1
   ```

It targets `http://localhost/api` by default, which is the app running with Docker. For an API started with `dotnet run`, change `$baseUrl` at the top of the script. The script is safe to run again: games that already exist are skipped.

## Project structure

```
Controllers/   API routes
Data/          Entity Framework context (AppDbContext)
DTOs/          objects exchanged with the client
Models/        database entities
Services/      TokenService, IgdbService, SteamService, etc.
Migrations/    PostgreSQL migrations
Requests/      .http requests and seed script
```
