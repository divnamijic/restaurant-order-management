# Restaurant Order Management

A restaurant order management application developed as part of the Abysalto Junior Backend Developer technical assignment.

The application allows users to create and view restaurant orders, update their statuses, calculate order totals, and sort orders by total amount or time created. Order and menu item data is stored in a MariaDB database.

## Features

- Create new restaurant orders
- View all orders and their details
  - Customer's name
  - Status (pending, in preparation, completed)
  - Order time
  - Method of payment
  - Delivery address
  - Contact number
  - Note
  - Item description with name, quantity and price
  - The amount and currency of an individual order
- View available menu items
- Update order statuses:
  - Pending
  - Preparing
  - Completed
- Calculate order totals based on menu item prices and quantities
- Sort orders by:
  - Newest first
  - Highest total first
  - Lowest total first
- Store orders and order items in a database

## Technologies

- C# / ASP.NET Core Web API
- .NET 9
- Entity Framework Core 9
- MariaDB
- Pomelo.EntityFrameworkCore.MySql
- HTML, CSS and JavaScript

## Requirements

Before running the application, make sure you have installed:

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MariaDB](https://mariadb.org/download/)
- [MySQL Workbench](https://dev.mysql.com/downloads/workbench/) (optional, for visually viewing and managing the database)

MySQL Workbench is optional. It is only a graphical tool for inspecting the database; the application itself uses MariaDB.

## Database Setup

1. Start your MariaDB server.

If you're using macOS with Homebrew, run:

```bash
brew services start mariadb
```

2. Connect to MariaDB using your preferred database tool (e.g. MySQL Workbench or Terminal).

If you're using macOS with Homebrew, you can connect through Terminal with:

```bash
mariadb -u root -p
```

Enter your MariaDB password when prompted.

3. Create the database:

```sql
CREATE DATABASE RestaurantOrderManagement;
```

4. Configure your database connection string in `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=RestaurantOrderManagement;User=root;Password=YOUR_PASSWORD;"
  }
}
```

Replace `YOUR_PASSWORD` with your MariaDB password. Do not commit actual database credentials to GitHub.

5. From the project directory (`AbySalto.Junior`), apply the existing Entity Framework migrations:

```bash
dotnet ef database update
```

This creates the required database tables and inserts the initial menu items.

**Troubleshooting (macOS with Homebrew):**

If Terminal returns `command not found: mariadb`, try connecting using the full executable path:

```bash
$(brew --prefix mariadb)/bin/mariadb -u root -p
```

This automatically finds the MariaDB installation path instead of relying on a hardcoded path specific to one computer.

## Running the Application

Open a terminal in the `AbySalto.Junior` directory and run:

```bash
dotnet restore
dotnet build
dotnet run
```

Once the application starts, open:

- **Application:** http://localhost:5074
- **Swagger API documentation:** http://localhost:5074/swagger

The application URL may differ depending on your launch settings.

## API Endpoints

| Method | Endpoint                             | Description              |
| ------ | ------------------------------------ | ------------------------ |
| GET    | `/api/MenuItems`                     | Get all menu items       |
| GET    | `/api/Restaurant/orders`             | Get all orders           |
| GET    | `/api/Restaurant/orders/{id}`        | Get an order by ID       |
| POST   | `/api/Restaurant/orders`             | Create a new order       |
| PUT    | `/api/Restaurant/orders/{id}/status` | Update an order's status |

## Notes

- Menu items are initially populated using Entity Framework Core seed data.
- Order totals are calculated on the backend using the stored menu item prices and requested quantities.
- New orders are assigned the `Pending` status by default.
- All order data is persisted in MariaDB.
