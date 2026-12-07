# Car Rental Management System (WinForms)

A desktop car rental management application built with **C#**, **.NET 8**, **Windows Forms**, and **SQL Server (LocalDB)**. This project was developed as a final assignment for a Software Engineering course to demonstrate UI design, database connectivity, and business logic implementation.

## 📸 Screenshots
<img width="885" height="407" alt="Screenshot 2026-12-07 105951" src="https://github.com/user-attachments/assets/62057dea-9d54-4a7a-87a4-cef7cb41e875" />
<img width="422" height="204" alt="Screenshot 2026-12-07 105925" src="https://github.com/user-attachments/assets/32640edd-5eca-4b5a-b3aa-8c7cd2b703d5" />



## ✨ Features
- **Admin Authentication:** Secure login screen with a splash screen intro.
- **Booking Dashboard:** View all available cars dynamically populated from the database using `DataGridView`.
- **Smart Pricing Calculator:** Automatically calculates the total rental price based on:
  - Selected number of days (Validated between 1 and 28 days).
  - Optional extras: Breakdown Cover and Unlimited Mileage.
- **Transaction Safety:** Uses SQL Transactions (`SqlTransaction`) to ensure that a booking is only confirmed if the car's availability is successfully updated in the database.
- **Rented Cars Tracker:** A dedicated tab to view all currently rented vehicles and customer details.
- **Return Car Function:** Returns the car to the available pool with a single click.
- **Revenue Tracking:** Dashboard dynamically calculates and displays the total revenue generated from all bookings.

## 🛠️ Technologies Used
- **Language:** C# (.NET 8)
- **Framework:** Windows Forms (WinForms)
- **Database:** SQL Server LocalDB (`Cars.mdf`)
- **Data Access:** `Microsoft.Data.SqlClient`
- **IDE:** Visual Studio 2022

## ⚙️ How to Run This Project
1. Clone this repository to your local machine.
2. Open the `FinalProject.sln` file in Visual Studio 2022.
3. Ensure NuGet packages are restored.
4. **Important Database Step:** Open `MainForm.cs` and locate the `connectionString` variable. Update the file path to point to the location of `Cars.mdf` on **your** specific computer.
5. Build and run the application (Press `F5`).

## 🔐 Default Login Credentials
For demonstration purposes, the admin login is currently hardcoded:
- **Username:** `sta001`
- **Password:** `givemethekeys123`

## 📂 Project Structure
- `Program.cs` - Application entry point (Starts the splash screen).
- `SplashFrom.cs` - Animated splash screen that transitions to the login.
- `LoginForm.cs` - Admin authentication.
- `MainForm.cs` - The core logic for booking, calculating prices, returning cars, and managing SQL queries.
- `SQLCARSDATA.sql` / `SQLALREADYRENTED.sql` - SQL scripts used to create and populate the initial database.

---
