
using EquipmentRental.Api.Controllers;
using EquipmentRental.Application.DTOs;
using EquipmentRental.Domain.Entities;
using EquipmentRental.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Tests;

public class EquipmentControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly EquipmentController _controller;

    public EquipmentControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        _context.Equipment.AddRange(
            new Equipment
            {
                Id = 1,
                Name = "Epson Projector",
                Description = "Full HD projector",
                Category = "Electronics",
                PricePerDay = 25m,
                IsAvailable = true
            },
            new Equipment
            {
                Id = 2,
                Name = "Canon EOS R6",
                Description = "Mirrorless digital camera",
                Category = "Photography",
                PricePerDay = 45m,
                IsAvailable = true
            },
            new Equipment
            {
                Id = 3,
                Name = "Karcher K5",
                Description = "High pressure washer",
                Category = "Cleaning Equipment",
                PricePerDay = 20m,
                IsAvailable = false
            }
        );

        _context.SaveChanges();

        _controller = new EquipmentController(_context);
    }

    [Fact]
    public async Task GetAll_ReturnsAllEquipment()
    {
        var result = await _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var equipment = Assert.IsType<List<EquipmentDto>>(okResult.Value);

        Assert.Equal(3, equipment.Count);
        Assert.Contains(equipment, e => !e.IsAvailable);
        Assert.Equal(new[] { 1, 2, 3 }, equipment.Select(e => e.Id));
    }

    [Fact]
    public async Task GetAll_OnlyAvailableTrue_ReturnsAvailableEquipment()
    {
        var result = await _controller.GetAll(onlyAvailable: true);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var equipment = Assert.IsType<List<EquipmentDto>>(okResult.Value);

        Assert.Equal(2, equipment.Count);
        Assert.All(equipment, e => Assert.True(e.IsAvailable));
        Assert.DoesNotContain(equipment, e => e.Id == 3);
    }

    [Fact]
    public async Task GetAll_OnlyAvailableFalse_ReturnsAllEquipment()
    {
        var result = await _controller.GetAll(onlyAvailable: false);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var equipment = Assert.IsType<List<EquipmentDto>>(okResult.Value);

        Assert.Equal(3, equipment.Count);
        Assert.Contains(equipment, e => !e.IsAvailable);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsEquipment()
    {
        var result = await _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var equipment = Assert.IsType<EquipmentDto>(okResult.Value);

        Assert.Equal(1, equipment.Id);
        Assert.Equal("Epson Projector", equipment.Name);
        Assert.Equal(25m, equipment.PricePerDay);
        Assert.True(equipment.IsAvailable);
    }

    [Fact]
    public async Task GetById_UnavailableEquipment_ReturnsDetails()
    {
        var result = await _controller.GetById(3);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var equipment = Assert.IsType<EquipmentDto>(okResult.Value);

        Assert.Equal("Karcher K5", equipment.Name);
        Assert.False(equipment.IsAvailable);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
