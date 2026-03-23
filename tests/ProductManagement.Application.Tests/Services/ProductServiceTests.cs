using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Mappings;
using ProductManagement.Application.Services;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly IMapper _mapper;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<ProductProfile>());
        _mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();
        _sut = new ProductService(_repositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Product A", Price = 10.0m, StockQuantity = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Product B", Price = 20.0m, StockQuantity = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repositoryMock.Setup(r => r.GetAllAsync(null, 1, 10)).ReturnsAsync((products, 2));

        var result = await _sut.GetAllAsync(null, 1, 10);

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ShouldReturnProductDto()
    {
        var product = new Product { Id = 1, Name = "Test", Price = 9.99m, StockQuantity = 10, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Test");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductNotFound_ShouldReturnNull()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await _sut.GetByIdAsync(99);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateAndReturnProductDto()
    {
        var request = new CreateProductRequest { Name = "New Product", Price = 15.0m, StockQuantity = 20 };
        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => { p.Id = 1; return p; });

        var result = await _sut.CreateAsync(request);

        result.Should().NotBeNull();
        result.Name.Should().Be("New Product");
        result.Price.Should().Be(15.0m);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductExists_ShouldReturnUpdatedDto()
    {
        var existing = new Product { Id = 1, Name = "Old", Price = 5.0m, StockQuantity = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var request = new UpdateProductRequest { Name = "Updated", Price = 99.0m, StockQuantity = 50 };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Product>())).ReturnsAsync((Product p) => p);

        var result = await _sut.UpdateAsync(1, request);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Updated");
        result.Price.Should().Be(99.0m);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductNotFound_ShouldReturnNull()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await _sut.UpdateAsync(99, new UpdateProductRequest { Name = "X", Price = 1, StockQuantity = 1 });

        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_ShouldReturnTrue()
    {
        var product = new Product { Id = 1, Name = "To Delete", Price = 1.0m, StockQuantity = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _repositoryMock.Setup(r => r.DeleteAsync(product)).Returns(Task.CompletedTask);

        var result = await _sut.DeleteAsync(1);

        result.Should().BeTrue();
        _repositoryMock.Verify(r => r.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductNotFound_ShouldReturnFalse()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await _sut.DeleteAsync(99);

        result.Should().BeFalse();
    }
}
