# Chinese Auction API

Server side of a Chinese auction system: donors contribute prizes, users buy tickets, and a winner is drawn at random for each prize. The Angular client is in a separate repository: [chinese-auction-client](https://github.com/r8652/chinese-auction-client).

## Features

- **Users**: registration and login with JWT and hashed passwords
- **Prizes**: view and filter by price and category; add, update and delete (admin)
- **Donors**: add, update, delete, and view the prizes of each donor (admin)
- **Basket**: add tickets, view the basket, complete an order
- **Raffle**: random draw among purchased tickets, and a winners report (admin)

## Tech stack

| Area | Technology |
|---|---|
| Server | C#, ASP.NET Core Web API (.NET 9) |
| Database | SQL Server, Entity Framework Core (Code First) |
| Authentication | JWT Bearer |
| API documentation | Swagger |
| Client | Angular |

## Architecture

```
Controllers  ->  Services  ->  Repositories  ->  Entity Framework Core  ->  SQL Server
```

Each layer depends on interfaces, connected through dependency injection. DTOs are used for requests and for most user-facing responses.

## Running locally

Requirements: .NET 9 SDK, SQL Server, and the EF Core tools (`dotnet tool install --global dotnet-ef`).

```bash
dotnet user-secrets set "ConnectionStrings:connection" "Server=YOUR_SERVER;Database=ChineseAuction;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_RANDOM_KEY_OF_AT_LEAST_32_CHARACTERS"

# Optional: creates the first admin user on startup
dotnet user-secrets set "AdminUser:UserName" "YOUR_ADMIN_NAME"
dotnet user-secrets set "AdminUser:Password" "YOUR_ADMIN_PASSWORD"

dotnet ef database update
dotnet run
```

In development, open `/swagger` at the address printed in the terminal. The API accepts requests from an Angular client at `http://localhost:4200`.

## Author

Racheli Cohen, software practical engineer
