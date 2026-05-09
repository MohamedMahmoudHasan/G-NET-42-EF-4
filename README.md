# 🏦 National Bank Management System - Data Layer

An advanced EF Core Code-First implementation for a banking infrastructure. This project simulates a real-world banking data layer, focusing on data integrity, complex relational mapping, and robust transaction tracking.

## 🚀 Key Technical Features

### 🔹 1. Advanced Relational Mapping
- **One-to-One:** Linked `Branch` and `Manager` with strict principal/dependent constraints.
- **One-to-Many:** Structured relationships between `Branch-Account` and `Account-Transaction`.
- **Many-to-Many (with Payload):** Implemented a bridge entity (`CustomerAccount`) to manage joint accounts, ownership roles (Primary/Co-holder), and account statuses.

### 🔹 2. Fluent API Configuration
- Defined **Composite Keys** for many-to-many relationship tracking.
- Enforced **Unique Constraints** on sensitive fields like `NationalId` and `BranchCode`.
- Configured **Cascade Delete logic** to handle the removal of "orphan" accounts when the last owner is deleted.

### 🔹 3. Robust Data Operations
- **Interactive Menu:** A console-based UI that handles full CRUD operations with input validation.
- **Eager Loading:** Utilized `.Include()` and `.ThenInclude()` for deep object graph retrieval.
- **Data Seeding:** Automated initial data setup for Branches and Managers to ensure immediate system usability.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET 8.0 / 9.0
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Tools:** Migrations, Fluent API, LINQ

## 🏗️ Database Schema
The system architecture revolves around 5 core entities:
1. **Branch:** The physical operational hub.
2. **Manager:** Dedicated personnel for each branch.
3. **Customer:** Profiles for Individuals or Businesses.
4. **Account:** Savings, Current, or Business accounts.
5. **Transaction:** Automated logging of all financial movements.

## 📂 Project Structure
- `Entities/`: Domain models and Enums.
- `Data/`: DbContext and Fluent API configurations.
- `Program.cs`: The interactive application entry point.

## 🔧 How to Run
1. Clone the repository.
2. Update the Connection String in `AppDbContext`.
3. Run `Update-Database` in the Package Manager Console.
4. Start the application!

---
Developed as part of the ITI / Route training program by **Mohamed Mahmoud Hasan Saad**.
