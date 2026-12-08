# E-Commerce Product Management System (Lab 8)

An ASP.NET Core Razor Pages web application using **C#**, **SQL Server**, and **ADO.NET** (`Microsoft.Data.SqlClient`) with a clean **Repository Pattern** (`IProductRepository` / `ProductRepository`).

## Project Structure

- `EcommerceProductManagement.slnx` — Solution file for **Visual Studio Community 2026**
- `EcommerceProductManagement/` — ASP.NET Core Razor Pages web project (.NET 10)
  - `Models/Product.cs` — Product entity with data annotations and validation
  - `Repositories/IProductRepository.cs` — Repository interface for product CRUD operations
  - `Repositories/ProductRepository.cs` — Parameterized ADO.NET SQL Server repository
  - `Pages/Index.cshtml` — Home dashboard with inventory summary metrics
  - `Pages/Products/Index.cshtml` — Product list with search and category filter
  - `Pages/Products/Create.cshtml` — Add a new product
  - `Pages/Products/Details.cshtml` — View product details
  - `Pages/Products/Edit.cshtml` — Update an existing product
  - `Pages/Products/Delete.cshtml` — Confirm and delete a product
- `Database/CreateProductsTable.sql` — SQL Server script to create `EcommerceProductsDb`, `dbo.Products`, and seed sample products

## Running in Visual Studio Community 2026

1. **Create the database** (if not already initialized):
   - Connect to `(localdb)\MSSQLLocalDB` (or your SQL Server instance) and run `Database/CreateProductsTable.sql`.
   - If you use a different SQL Server instance, update `ConnectionStrings:DefaultConnection` in `EcommerceProductManagement/appsettings.json`.
2. **Open the solution**:
   - Open `EcommerceProductManagement.slnx` in **Visual Studio Community 2026**.
3. **Run the app**:
   - Press **F5**.
