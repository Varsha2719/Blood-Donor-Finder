# 🩸 Blood Donor Finder

A web application that helps people find blood donors quickly by **blood group** and **city**, and lets volunteers register as donors.
Built with **ASP.NET Core MVC (.NET 8)** and **SQL Server** using ADO.NET.

## Features
- Register as a blood donor (with server-side validation)
- Search donors by blood group and city
- Delete donor records
- Parameterized SQL queries (protects against SQL injection)
- Responsive UI built with Bootstrap 5

## Tech Stack
C# · ASP.NET Core MVC · SQL Server · ADO.NET (Microsoft.Data.SqlClient) · Razor · Bootstrap 5

## Screenshots
| Home | Find Donors | Register |
|---|---|---|
| ![Home](screenshots/home.png) | ![List](screenshots/donors.png) | ![Register](screenshots/register.png) |

## Project Structure
```
Controllers/   HomeController, DonorController
Models/        Donor.cs
Data/          DonorRepository.cs (all SQL queries)
Views/         Razor views (Home, Donor, Shared layout)
Database.sql   Database, table and sample data
```

## Getting Started
1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download) and SQL Server Express.
2. Run `Database.sql` in SSMS to create the `BloodDonorDB` database and `Donors` table.
3. Check the connection string in `appsettings.json` and update the server name if needed.
4. Run the app:
   ```bash
   dotnet restore
   dotnet run
   ```
5. Open `http://localhost:5000` in your browser.

## Future Improvements
- Admin login, edit donor details, donor availability status, pagination

## Author
**Varsha** · [GitHub](https://github.com/Varsha2719)
