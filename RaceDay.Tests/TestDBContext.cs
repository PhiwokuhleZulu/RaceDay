using Microsoft.EntityFrameworkCore;
using RaceDay.Data;
using RaceDay.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RaceDay.Tests
{
    internal class TestDBContext
    {
        public static RaceDayDBContext CreateInMemoryDBContext()
        {
            var options = new DbContextOptionsBuilder<RaceDayDBContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new RaceDayDBContext(options);
            context.Database.EnsureCreated();

            // Seeding standard roles
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleID = 1, RoleName = "Organiser" },
                    new Role { RoleID = 2, RoleName = "Participant" }
                );
                context.SaveChanges();
            }
            return context;
        }
    }
}
