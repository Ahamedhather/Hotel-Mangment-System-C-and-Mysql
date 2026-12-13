# Hotel Management System

## Project Overview

The **Hotel Management System** is a desktop application developed using C# Windows Forms and MySQL. This system helps hotel staff manage hotel operations efficiently, including room management, reservations, and other hotel-related activities.

The application connects to a MySQL database using XAMPP to store and manage hotel information.

## Features

### 1. Room Management
- Add new rooms.
- Edit existing room details.
- Delete room records.
- View room information.
- Check room availability and status.

### 2. Reservation Management
- Create new reservations.
- Modify existing reservations.
- Cancel reservations.
- View reservation details.
- Manage check-in and check-out dates.

### 3. Database Management
- Store hotel room details.
- Store reservation information.
- Manage records using MySQL.
- Display database records in DataGridView.

### 4. Login System
- Secure user login.
- Validate username and password.
- Access the system after successful authentication.

## Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Windows Forms
- **Database:** MySQL
- **Database Server:** XAMPP
- **IDE:** Visual Studio
- **MySQL Connector:** MySql.Data

## Prerequisites

Before running this project, install the following software:

1. Visual Studio 2022 or later.
2. XAMPP Server.
3. MySQL Database.
4. MySQL.Data NuGet Package.

## Database Setup

1. Open XAMPP Control Panel.
2. Start Apache and MySQL.
3. Open phpMyAdmin.
4. Create a database named `HotelManagement`.
5. Create the required database tables.

```sql
CREATE DATABASE HotelManagement;
USE HotelManagement;
```

Create the Rooms table:

```sql
CREATE TABLE Rooms (
    RoomID INT AUTO_INCREMENT PRIMARY KEY,
    RoomNumber VARCHAR(50) NOT NULL,
    RoomType VARCHAR(50) NOT NULL,
    Status VARCHAR(20) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
```

Create the Reservations table:

```sql
CREATE TABLE Reservations (
    ReservationID INT AUTO_INCREMENT PRIMARY KEY,
    RoomID INT NOT NULL,
    GuestName VARCHAR(100) NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL,
    FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);
```

## MySQL Connection

Use the following connection string in your C# application:

```csharp
string connectionString =
"server=localhost;user id=root;password=;database=HotelManagement;";
```

If your MySQL root account has a password, update the connection string accordingly.

## Installation and Execution

1. Clone or download this repository.
2. Open the project using Visual Studio.
3. Start Apache and MySQL from XAMPP.
4. Create the `HotelManagement` database.
5. Execute the SQL table creation scripts.
6. Install the `MySql.Data` NuGet package.
7. Check the database connection string.
8. Build and run the project.
9. Log in to access the Hotel Management System.

## Project Demonstration

Watch the project demonstration video on YouTube:

[**Hotel Management System – Project Demo**](https://youtu.be/Ep2xwxmiVyA?si=lVf_OaQALHFm6UaU)

## Author

**Ahamed Hather**

## License

This project is developed for educational purposes.
