using Microsoft.AspNetCore.Mvc;
using RaceDay.Controllers;
using RaceDay.DTOs;
using RaceDay.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RaceDay.Tests
{
    public class EventTests
    {
        [Fact]
        public async Task CreateEvent_OrganiserRole_ReturnsCreatedAtAction()
        {
            // Arrange
            using var context = TestDBContext.CreateInMemoryDBContext();
            var organiser = new User
            {
                UserID = 10,
                FirstName = "Org",
                LastName = "User",
                Email = "org@test.com",
                PasswordHash = "hash",
                RoleID = 1 // Organiser
            };
            context.Users.Add(organiser);
            await context.SaveChangesAsync();

            var controller = new EventsController(context);
            var eventDto = new CreateEventDto
            {
                EventName = "Cape Coastal 10k",
                Description = "Road race along the coast",
                EventDate = DateTime.UtcNow.AddDays(30),
                EventTime = new TimeSpan(7, 0, 0),
                Location = "Cape Town",
                Distance = 10.0m,
                EventType = "run",
                OrganiserID = 10
            };

            // Act
            var result = await controller.CreateEvent(eventDto);

            // Assert
            var actionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var response = Assert.IsType<EventResponseDto>(actionResult.Value);
            Assert.Equal("Cape Coastal 10k", response.EventName);
        }

        [Fact]
        public async Task CreateEvent_ParticipantRole_ReturnsForbidden403()
        {
            // Arrange: Participant user attempting to create an event
            using var context = TestDBContext.CreateInMemoryDBContext();
            var participant = new User
            {
                UserID = 20,
                FirstName = "Part",
                LastName = "User",
                Email = "part@test.com",
                PasswordHash = "hash",
                RoleID = 2 // Participant
            };
            context.Users.Add(participant);
            await context.SaveChangesAsync();

            var controller = new EventsController(context);
            var eventDto = new CreateEventDto
            {
                EventName = "Unauthorized Marathon",
                EventDate = DateTime.UtcNow.AddDays(10),
                EventTime = new TimeSpan(6, 0, 0),
                Distance = 42.2m,
                EventType = "run",
                OrganiserID = 20
            };

            // Act
            var result = await controller.CreateEvent(eventDto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(403, objectResult.StatusCode);
        }
    }
}
