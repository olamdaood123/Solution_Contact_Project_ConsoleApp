# Contacts Management System (3-Tier Architecture)

A robust and scalable Console Application built with C# and SQL Server, implementing the 3-Tier Architecture pattern to ensure a clean separation of concerns, maintainability, and reusability.

## 🏗️ Architecture Breakdown

The project is structured into three distinct layers:

### 1. Data Access Layer (ContactsDataAccessLayer)
* Responsible for direct communication with the SQL Server Database.
* Contains database connection logic and safe execution of queries (CRUD operations: Create, Read, Update, Delete).

### 2. Business Logic Layer (ContactBusinessLayer)
* Acts as the intermediary layer between the Presentation and Data Access layers.
* Validates inputs, handles core business logic rules, and verifies data before processing or saving.

### 3. Presentation Layer (Contact_ConsoleApp_PresentationLayer)
* The User Interface (Console Application) where the user interacts with the system.
* Displays menus and formats output to the user.

## 🚀 Key Features
* Full CRUD functionality (Find, Add, Update, and Delete records).
* Structured database connectivity.
* Input validation inside the business logic layer.

## 🛠️ Technologies Used
* Language: C# (.NET)
* Database: SQL Server
* Pattern: Object-Oriented Programming (OOP) & 3-Tier Architecture
