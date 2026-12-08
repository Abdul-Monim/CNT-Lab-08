using System.Data;
using EcommerceProductManagement.Models;
using Microsoft.Data.SqlClient;

namespace EcommerceProductManagement.Repositories;

/// <summary>
/// ADO.NET implementation of <see cref="IProductRepository"/> backed by SQL Server.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(string? searchTerm = null, string? category = null)
    {
        const string sql = """
            SELECT Id, Name, Price, Category, Stock, Description, CreatedAt
            FROM dbo.Products
            WHERE (@SearchTerm IS NULL OR Name LIKE @SearchPattern OR Description LIKE @SearchPattern)
              AND (@Category IS NULL OR Category = @Category)
            ORDER BY Id DESC;
            """;

        var products = new List<Product>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        var trimmedSearch = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();
        var trimmedCategory = string.IsNullOrWhiteSpace(category) ? null : category.Trim();

        command.Parameters.Add("@SearchTerm", SqlDbType.NVarChar, 150).Value =
            (object?)trimmedSearch ?? DBNull.Value;
        command.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 160).Value =
            trimmedSearch is null ? DBNull.Value : $"%{trimmedSearch}%";
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 80).Value =
            (object?)trimmedCategory ?? DBNull.Value;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            products.Add(MapProduct(reader));
        }

        return products;
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync()
    {
        const string sql = """
            SELECT DISTINCT Category
            FROM dbo.Products
            ORDER BY Category ASC;
            """;

        var categories = new List<string>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            categories.Add(reader.GetString(0));
        }

        return categories;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Name, Price, Category, Stock, Description, CreatedAt
            FROM dbo.Products
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapProduct(reader);
        }

        return null;
    }

    public async Task<int> AddAsync(Product product)
    {
        const string sql = """
            INSERT INTO dbo.Products (Name, Price, Category, Stock, Description)
            VALUES (@Name, @Price, @Category, @Stock, @Description);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddProductParameters(command, product);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        const string sql = """
            UPDATE dbo.Products
            SET Name = @Name,
                Price = @Price,
                Category = @Category,
                Stock = @Stock,
                Description = @Description
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;
        AddProductParameters(command, product);

        await connection.OpenAsync();
        var affected = await command.ExecuteNonQueryAsync();
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Products WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        var affected = await command.ExecuteNonQueryAsync();
        return affected > 0;
    }

    private static void AddProductParameters(SqlCommand command, Product product)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = product.Name.Trim();

        var priceParam = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParam.Precision = 10;
        priceParam.Scale = 2;
        priceParam.Value = product.Price;

        command.Parameters.Add("@Category", SqlDbType.NVarChar, 80).Value = product.Category.Trim();
        command.Parameters.Add("@Stock", SqlDbType.Int).Value = product.Stock;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value =
            string.IsNullOrWhiteSpace(product.Description) ? DBNull.Value : product.Description.Trim();
    }

    private static Product MapProduct(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Name = reader.GetString(reader.GetOrdinal("Name")),
        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
        Category = reader.GetString(reader.GetOrdinal("Category")),
        Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
        Description = reader.IsDBNull(reader.GetOrdinal("Description"))
            ? null
            : reader.GetString(reader.GetOrdinal("Description")),
        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
    };
}
