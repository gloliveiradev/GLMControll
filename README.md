# GLM Inventory Control

Legacy college project modernized for public hosting.

GLM Inventory Control is a Windows Forms (.NET Framework 4.7.2) desktop application for inventory, product, supplier, employee, customer, and order management, backed by SQL Server.

## Features

- Product and department registration
- Inventory entries with batch tracking
- Supplier, employee, and customer management
- Order creation with payment and installment support
- Daily movement and report views

## Tech Stack

- C# / .NET Framework 4.7.2
- Windows Forms
- SQL Server

## Repository Structure

- `glm-inventory-control/` (solution root)
  - `glm-inventory-control.sln`
  - `glm-inventory-control/` (WinForms project)
  - `database.sql` (schema + views + constraints)
  - `trigger-update-order-price.sql`
  - `trigger-remove-from-inventory.sql`

## Database Setup

The application expects SQL Server at:

`Server=GUSTAVOPC\\SQLEXPRESS;Database=GLM_INVENTORY_CONTROL;Trusted_Connection=true;TrustServerCertificate=True`

On startup, the app checks if `GLM_INVENTORY_CONTROL` exists and creates it automatically when missing.

To create all tables, views, and constraints, run:

1. `database.sql`
2. `trigger-update-order-price.sql`
3. `trigger-remove-from-inventory.sql`

## Running the Application

1. Open `glm-inventory-control/glm-inventory-control.sln` in Visual Studio.
2. Build the solution.
3. Run the WinForms project.

## License

This project is licensed under the MIT License. See `LICENSE` for details.
