using DTSTechTest.Controllers;
using DTSTechTest.Data;
using DTSTechTest.Models.DTOs;
using DTSTechTest.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
using MyTaskStatus = DTSTechTest.Models.Entities.TaskStatus;

namespace DTSTechTest.Tests
{
    public class TaskControllerTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateTask_ValidInput_ReturnsOkAndSavesTask()
        {
            var context = GetDbContext();
            var controller = new TasksController(context);

            var dto = new CreateTaskDto
            {
                Title = "Test Task",
                Description = "Test Description",
                Status = 1,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            var result = await controller.CreateTask(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItem>(okResult.Value);

            Assert.Equal(dto.Title, task.Title);
            Assert.Equal(dto.Description, task.Description);
            Assert.Equal((Models.Entities.TaskStatus)dto.Status, task.Status);
            Assert.Equal(dto.DueDateTime, task.DueDateTime);

            Assert.Single(context.Tasks);
        }

        [Fact]
        public async Task CreateTask_InvalidModel_ReturnsBadRequest()
        {
            // Arrange
            var context = GetDbContext();
            var controller = new TasksController(context);

            controller.ModelState.AddModelError("Title", "Required"); // simulate validation error

            var dto = new CreateTaskDto
            {
                Title = null,
                Description = "Test",
                Status = 1,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            // Act
            var result = await controller.CreateTask(dto);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(context.Tasks); // task should not be saved
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task CreateTask_StatusMapping_WorksCorrectly(int statusValue)
        {
            // Arrange
            var context = GetDbContext();
            var controller = new TasksController(context);

            var dto = new CreateTaskDto
            {
                Title = "Test Task",
                Description = "Test",
                Status = statusValue,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            // Act
            var result = await controller.CreateTask(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItem>(okResult.Value);

            Assert.Equal((Models.Entities.TaskStatus)statusValue, task.Status);
        }

        [Fact]
        public async Task CreateTask_OptionalDescription_NullDescription_Succeeds()
        {
            // Arrange
            var context = GetDbContext();
            var controller = new TasksController(context);

            var dto = new CreateTaskDto
            {
                Title = "No Description Task",
                Description = null,
                Status = 0,
                DueDateTime = DateTime.UtcNow.AddDays(1)
            };

            // Act
            var result = await controller.CreateTask(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItem>(okResult.Value);

            Assert.Null(task.Description);
            Assert.Single(context.Tasks);
        }
    }
}
