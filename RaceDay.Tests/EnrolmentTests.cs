using RaceDay.Models;
using System;
using System.Collections.Generic;
using System.Text;
using RaceDay.Controllers;
using RaceDay.DTOs;
using Xunit;
using Microsoft.AspNetCore.Mvc;

namespace RaceDay.Tests
{
    public class EnrolmentTests
    {
        [Fact]
        public async Task Enrol_ParticipantRole_ReturnsCreated()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var participant = new User
            {
                UserID = 30,
                FirstName = "Athlete",
                LastName = "One",
                Email = "athlete@test.com",
                PasswordHash = "hash",
                RoleID = 2 //Participant
            };
            var ev = new Event
            {
                EventID = 1,
                EventName = "Park Run 5k",
                EventDate = DateTime.UtcNow.AddDays(5),
                EventTime = new TimeSpan(8, 0, 0),
                Location = "Johannesburg",
                Distance = 5.0m,
                EventType = "run",
                OrganiserID = 1
            };
            var category = new Category
            {
                CategoryID = 1,
                EventID = 1,
                CategoryName = "Open 5km"
            };

            context.Users.Add(participant);
            context.Events.Add(ev);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var controller = new EnrollmentsController(context);
            var dto = new CreateEnrolmentDto
            {
                UserID = 30,
                EventID = 1,
                CategoryID = 1
            };

            // Act
            var result = await controller.Enrol(dto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, objectResult.StatusCode);
        }

        [Fact] 
        public async Task Enrol_DuplicateEnrolment_ReturnsConflict409()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var participant = new User { UserID = 35, FirstName = "A", LastName = "B", Email = "ab@test.com", PasswordHash = "h", RoleID = 2 };
            var ev = new Event { EventID = 2, EventName = "Fun Walk", EventDate = DateTime.UtcNow, EventTime = new TimeSpan(9, 0, 0), Location = "Pretoria", Distance = 5m, EventType = "walk", OrganiserID = 1 };
            var category = new Category { CategoryID = 2, EventID = 2, CategoryName = "Walkers" };

            context.Users.Add(participant);
            context.Events.Add(ev);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var controller = new EnrollmentsController(context);
            var dto = new CreateEnrolmentDto { UserID = 35, EventID = 2, CategoryID = 2 };

            // Act If First enrolment succeeds
            await controller.Enrol(dto);
            // Act for the second enrolment for the same event
            var duplicateResult = await controller.Enrol(dto);

            // Assert 
            var conflict = Assert.IsType<ConflictObjectResult>(duplicateResult.Result);
            Assert.Equal(409, conflict.StatusCode);
        }
    }
}
