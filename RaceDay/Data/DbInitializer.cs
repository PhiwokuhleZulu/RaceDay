using RaceDay.Models;

namespace RaceDay.Data
{
    public static class DbInitializer
    {
        public static void SeedRoles(RaceDayDBContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleName = "Organiser" },
                    new Role { RoleName = "Participant" }
                    );
                context.SaveChanges();
            }
        }
    }
}
