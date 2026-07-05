# Restaurant Manager – WPF Desktop Application

A desktop application for managing a restaurant with online orders, developed in **C#**, **WPF**, and **SQL Server**.  
The project was built using the **MVVM pattern**, data binding, a layered architecture, and a normalized relational database.

The application allows users to browse the restaurant menu, search dishes and menus by different criteria, place food orders as authenticated clients, and manage restaurant data and orders as employees.

## Technologies Used

- **C#**
- **WPF**
- **XAML**
- **MVVM**
- **Data Binding**
- **SQL Server**
- **Entity Framework Core**
- **Stored Procedures**
- **Microsoft.Data.SqlClient**
- **LINQ**
- **Async / Await**
- **ObservableCollection**
- **ICommand / RelayCommand**
- **INotifyPropertyChanged**
- **Visual Studio**

## Architecture

The application is structured using a layered architecture:

- **Presentation Layer**
  - WPF views and XAML interfaces
  - data binding between views and view models
  - role-based interface visibility for guests, clients, and employees

- **ViewModel Layer**
  - handles UI state and user actions
  - exposes bindable properties and commands
  - uses `INotifyPropertyChanged` through a shared `BaseViewModel`

- **Business Logic Layer**
  - validates input data
  - applies business rules
  - handles menu searching, order placement, discounts, delivery fees, stock validation, and order status changes

- **Data Access Layer**
  - communicates with SQL Server
  - uses Entity Framework Core and stored procedures
  - maps database results to application models
  - uses SQL parameters to avoid SQL injection

- **Database Layer**
  - SQL Server relational database
  - normalized tables and relationships
  - stored procedures for insert, update, delete, select, authentication, order handling, and stock updates

## Main Features

- restaurant menu display grouped by categories
- dishes and composed menus
- dish images and allergen information
- search by dish/menu name
- search by allergen with contains / does not contain logic
- guest mode for browsing the menu
- client account registration and login
- order creation for authenticated clients
- cart management with multiple quantities
- order history for clients
- active order tracking
- order cancellation
- employee dashboard
- employee order management
- order status updates
- low-stock dish reporting
- CRUD operations for categories and dishes
- automatic stock decrement when an order is delivered
- discounts and delivery fees based on configurable values
- role-based access for guests, clients, and employees

## Database Design

The application uses a SQL Server database designed around restaurant entities and their relationships.

Main tables include:

- `Users`
- `Categories`
- `Dishes`
- `Menus`
- `MenuDishes`
- `Allergens`
- `DishAllergens`
- `DishImages`
- `Orders`
- `OrderItems`

The database includes one-to-many and many-to-many relationships, such as:

- one category can contain multiple dishes
- one category can contain multiple menus
- one dish can have multiple allergens
- one menu can contain multiple dishes
- one user can have multiple orders
- one order can contain multiple dishes and menus

Stored procedures are used for operations such as:

- inserting users, categories, dishes, menus, orders, and order items
- updating categories, dishes, menus, and order statuses
- deleting categories, dishes, and menus
- selecting categories, orders, active orders, user orders, and low-stock dishes
- authenticating users
- counting recent orders
- decrementing stock after delivery

## MVVM and Data Binding

The project follows the **MVVM** pattern.

The views are kept separate from the application logic, while view models expose bindable properties and commands used by the WPF interface.

Examples of MVVM elements used in the project:

- `BaseViewModel` implements `INotifyPropertyChanged`
- `RelayCommand` implements `ICommand`
- `ObservableCollection` is used for dynamic UI lists
- XAML bindings connect UI controls to view model properties
- converters are used for conditional visibility
- commands are used for login, registration, searching, ordering, CRUD actions, and status updates

## OOP and Design Principles

The project uses object-oriented programming to separate responsibilities across models, services, data access classes, and view models.

### Encapsulation

Entities and services expose behavior through methods and properties while keeping implementation details separated between layers.

Examples:

- `UserBLL` handles authentication and registration validation
- `OrderBLL` handles order rules, discounts, delivery fees, stock checks, and final delivery logic
- `DishBLL` and `CategoryBLL` validate CRUD operations before calling the data layer
- DAL classes isolate SQL Server access from the rest of the application

### Separation of Concerns

The application separates:

- UI logic from business logic
- business validation from database access
- database operations from view models
- session management from authentication logic
- configuration values from business rules

### Single Responsibility Principle

Several classes have focused responsibilities:

- `MenuViewModel` manages menu display and search actions
- `OrderViewModel` manages cart and client orders
- `EmployeeViewModel` manages employee reports and order status changes
- `UserBLL` handles user-related business logic
- `OrderDAL` handles order-related database operations
- `SessionManager` stores the current logged-in user state

### Repository-like Data Access

The DAL classes act as a repository-like layer between the business logic and SQL Server.  
They centralize database operations and use parameterized stored procedure calls.

## Design Patterns and Architectural Ideas

The project uses several design patterns and architectural concepts:

- **MVVM Pattern**
  - separates views, view models, and models

- **Command Pattern**
  - implemented through `RelayCommand` and WPF `ICommand`

- **Layered Architecture**
  - separates presentation, view models, business logic, data access, and database

- **Repository-like Pattern**
  - DAL classes isolate database access logic

- **Session Management**
  - `SessionManager` keeps track of the current authenticated user and role

- **Configuration-based Business Rules**
  - discount thresholds, delivery fees, frequency limits, and low-stock limits are stored in configuration/helper values

## Business Logic

The application implements several restaurant-specific business rules:

- only authenticated clients can place orders
- order codes are generated uniquely
- orders can contain both dishes and menus
- menus are composed of multiple dishes
- menu prices are calculated based on dish prices and a configured discount
- delivery cost is added when the order value is below a configured threshold
- discounts are applied when the order value exceeds a configured threshold
- stock is checked before placing an order
- stock is decremented when an order is marked as delivered
- employees can view active orders and low-stock dishes
- clients can cancel only active orders

