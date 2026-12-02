using Microsoft.AspNetCore.Mvc;
using RaceDay.Controllers;
using RaceDay.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RaceDay.Tests
{
    public class AuthTests
    {
        [Fact]
        public async Task Register_ValidParticipant_ReturnsCreated()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var controller = new AuthController(context);
            var dto = new RegisterDto
            {
                FirstName = "Test",
                LastName = "Subject",
                Email = "participant@test.com",
                PhoneNumber = "0823919283",
                Password = "Password123!",
                RoleName = "Participant"
            };

            // Act 
            var result = await controller.Register(dto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            var response = Assert.IsType<AuthResponseDto>(objectResult.Value);
            Assert.Equal("Participant", response.Role);
        }

        [Fact]
        public async Task Resiter_DuplicateEmail_ReturnsConflict()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var controller = new AuthController(context);
            var dto = new RegisterDto
            {
                FirstName = "Sipho",
                LastName = "Nkosi",
                Email = "duplicate@test.com",
                Password = "Password123!",
                RoleName = "Organiser"
            };
            await controller.Register(dto);

            // Act - attempting to register with the same email
            var duplicateResult = await controller.Register(dto);

            // Assert
            var conflict = Assert.IsType<ConflictObjectResult>(duplicateResult);
            Assert.Equal(409, conflict.StatusCode);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOk()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var controller = new AuthController(context);
            await controller.Register(new RegisterDto
            {
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane@test.com",
                Password = "SecurePassword1!",
                RoleName = "Organiser"
            });

            // Act
            var result = await controller.Login(new LoginDto
            {
                Email = "jane@test.com",
                Password = "SecurePassword1!"
            });

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var authResponse = Assert.IsType<AuthResponseDto>(okResult.Value);
            Assert.Equal("jane@test.com", authResponse.Email);
        }

        [Fact]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var controller = new AuthController(context);
            await controller.Register(new RegisterDto
            {
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane2@test.com",
                Password = "SecurePassword1!",
                RoleName = "Organiser"
            });

            // Act
            var result = await controller.Login(new LoginDto
            {
                Email = "jane2@test.com",
                Password = "WrongPassword!"
            });

            // Assert
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal(401, unauthorized.StatusCode);
        }
    }
}
