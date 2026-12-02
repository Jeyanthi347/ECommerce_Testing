
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;
using ECommerceAPI.Tests.Fixtures;
using Xunit;

namespace ECommerceAPI.Tests.Repositories;

public class ProductRepositoryTests : IClassFixture<SqliteDatabaseFixture>
{
    private readonly SqliteDatabaseFixture _fixture;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests(SqliteDatabaseFixture fixture)
    {
        _fixture = fixture;

        // Reset database before every test
        _fixture.ResetDatabase();

        // Create repository using SQLite context
        _repository = new ProductRepository(_fixture.Context);
    }

    // TEST 1: Get product when it exists
    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create product
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Test Laptop",
            Price = 65000m,
            StockQuantity = 10,
            ImageUrl = "laptop.jpg",
            Brand = "Dell",
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _repository.GetProductByIdAsync(product.ProductId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);
    }

    // TEST 2: Get product when it does not exist
    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        int productId = 999;

        // Act
        var result = await _repository.GetProductByIdAsync(productId);

        // Assert
        Assert.Null(result);
    }

    // TEST 3: Get products with pagination
    [Fact]
    public async Task GetProductsAsync_ShouldReturnProducts_WhenPaginationIsApplied()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create five products
        for (int i = 1; i <= 5; i++)
        {
            var product = new Product
            {
                ProductName = $"Product {i}",
                Description = $"Description {i}",
                Price = 1000m * i,
                StockQuantity = 10,
                CategoryId = category.CategoryId,
                Category = category,
                IsActive = true
            };

            _fixture.Context.Products.Add(product);
        }

        await _fixture.Context.SaveChangesAsync();

        // Act: Skip first product and take next two
        var result = await _repository.GetProductsAsync(1, 2);

        // Assert
        Assert.Equal(2, result.Count());
    }

    // TEST 4: Get products by category
    [Fact]
    public async Task GetProductsAsync_ShouldReturnOnlyMatchingCategoryProducts()
    {
        // Arrange: Create first category
        var category1 = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        // Arrange: Create second category
        var category2 = new Category
        {
            CategoryName = "Clothing",
            Description = "Clothing products",
            ImageUrl = "clothing.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.AddRange(category1, category2);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create laptop in Electronics
        var product1 = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category1.CategoryId,
            Category = category1,
            IsActive = true
        };

        // Arrange: Create shirt in Clothing
        var product2 = new Product
        {
            ProductName = "Shirt",
            Description = "Cotton Shirt",
            Price = 1000m,
            StockQuantity = 20,
            CategoryId = category2.CategoryId,
            Category = category2,
            IsActive = true
        };

        _fixture.Context.Products.AddRange(product1, product2);
        await _fixture.Context.SaveChangesAsync();

        // Act: Get only Electronics products
        var result = await _repository.GetProductsAsync(
            0, 10, category1.CategoryId);

        // Assert
        Assert.Single(result);

        Assert.All(result, product =>
            Assert.Equal(category1.CategoryId, product.CategoryId));
    }

    // TEST 5: Get total number of products
    [Fact]
    public async Task GetTotalProductsCountAsync_ShouldReturnTotalCount()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create first product
        var product1 = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        // Arrange: Create second product
        var product2 = new Product
        {
            ProductName = "Mouse",
            Description = "Wireless Mouse",
            Price = 500m,
            StockQuantity = 20,
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        _fixture.Context.Products.AddRange(product1, product2);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _repository.GetTotalProductsCountAsync();

        // Assert
        Assert.Equal(2, result);
    }

    // TEST 6: Get total products in a specific category
    [Fact]
    public async Task GetTotalProductsCountAsync_ShouldReturnCategoryCount()
    {
        // Arrange: Create two categories
        var category1 = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        var category2 = new Category
        {
            CategoryName = "Clothing",
            Description = "Clothing products",
            ImageUrl = "clothing.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.AddRange(category1, category2);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create laptop in Electronics
        var product1 = new Product
        {
            ProductName = "Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category1.CategoryId,
            Category = category1,
            IsActive = true
        };

        // Arrange: Create shirt in Clothing
        var product2 = new Product
        {
            ProductName = "Shirt",
            Price = 1000m,
            StockQuantity = 20,
            CategoryId = category2.CategoryId,
            Category = category2,
            IsActive = true
        };

        _fixture.Context.Products.AddRange(product1, product2);
        await _fixture.Context.SaveChangesAsync();

        // Act: Count only Electronics products
        var result = await _repository.GetTotalProductsCountAsync(
            category1.CategoryId);

        // Assert
        Assert.Equal(1, result);
    }

    // TEST 7: Add a new product
    [Fact]
    public async Task AddProductAsync_ShouldSaveAndReturnProduct()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create product
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            ImageUrl = "laptop.jpg",
            Brand = "Dell",
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        // Act
        var result = await _repository.AddProductAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.ProductId > 0);
        Assert.Equal("Laptop", result.ProductName);
    }

    // TEST 8: Update an existing product
    [Fact]
    public async Task UpdateProductAsync_ShouldUpdateProduct_WhenProductExists()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create product
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act: Change product details
        product.ProductName = "Updated Laptop";
        product.Price = 70000m;

        var result = await _repository.UpdateProductAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Laptop", result.ProductName);
        Assert.Equal(70000m, result.Price);
    }

    // TEST 9: Update a product that does not exist
    [Fact]
    public async Task UpdateProductAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange: Create a product with a non-existing ID
        var product = new Product
        {
            ProductId = 999,
            ProductName = "Unknown Product",
            Price = 1000m,
            StockQuantity = 5,
            CategoryId = 1
        };

        // Act
        var result = await _repository.UpdateProductAsync(product);

        // Assert
        Assert.Null(result);
    }

    // TEST 10: Delete an existing product
    [Fact]
    public async Task DeleteProductAsync_ShouldReturnTrue_WhenProductExists()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create product
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _repository.DeleteProductAsync(product.ProductId);

        // Assert
        Assert.True(result);
    }

    // TEST 11: Delete a product that does not exist
    [Fact]
    public async Task DeleteProductAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Arrange
        int productId = 999;

        // Act
        var result = await _repository.DeleteProductAsync(productId);

        // Assert
        Assert.False(result);
    }

    // TEST 12: Check whether a product exists
    [Fact]
    public async Task ProductExistsAsync_ShouldReturnTrue_WhenProductExists()
    {
        // Arrange: Create category
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            ImageUrl = "electronics.jpg",
            IsActive = true
        };

        _fixture.Context.Categories.Add(category);
        await _fixture.Context.SaveChangesAsync();

        // Arrange: Create product
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 65000m,
            StockQuantity = 10,
            CategoryId = category.CategoryId,
            Category = category,
            IsActive = true
        };

        _fixture.Context.Products.Add(product);
        await _fixture.Context.SaveChangesAsync();

        // Act
        var result = await _repository.ProductExistsAsync(product.ProductId);

        // Assert
        Assert.True(result);
    }

    // TEST 13: Check whether a product does not exist
    [Fact]
    public async Task ProductExistsAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Arrange
        int productId = 999;

        // Act
        var result = await _repository.ProductExistsAsync(productId);

        // Assert
        Assert.False(result);
    }
}
