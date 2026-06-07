using Microsoft.AspNetCore.Identity;

namespace KatalogGier.Data
{
    public static class DbInitializer
    {
        public static async Task Seed(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            
            var adminEmail = "admin@katalog.pl";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    IsAdmin = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            
            if (!context.Games.Any())
            {
                var games = new List<KatalogGier.Models.Game>
                {
                    new KatalogGier.Models.Game
                    {
                        Title = "Ace Combat 7 Skies Unknown",
                        Year = 2019,
                        Description = "Symulator lotniczy.",
                        Rating = 7.4,
                        PremiereDate = new DateTime(2019, 2, 1),
                        Producer = "Project Aces",
                        Publisher = "Bandai Namco Entertainment",
                        Pegi = 12,
                        Genre = "Symulator lotniczy"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Assassins Creed Origins",
                        Year = 2018,
                        Description = "Przygoda w starożytnym Egipcie.",
                        Rating = 7.0,
                        PremiereDate = new DateTime(2018, 10, 5),
                        Producer = "Ubisoft",
                        Publisher = "Ubisoft",
                        Pegi = 18,
                        Genre = "RPG Akcji"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Assassins Creed Odyssey",
                        Year = 2017,
                        Description = "Przygoda w starożytnej Grecji.",
                        Rating = 8.3,
                        PremiereDate = new DateTime(2017, 10, 27),
                        Producer = "Ubisoft",
                        Publisher = "Ubisoft",
                        Pegi = 18,
                        Genre = "RPG Akcji"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Batman Arkham Knight",
                        Year = 2015,
                        Description = "Batman walczy ze Scarecrowem.",
                        Rating = 7.8,
                        PremiereDate = new DateTime(2015, 6, 23),
                        Producer = "Rocksteady Studios",
                        Publisher = "Warner Bros. Games",
                        Pegi = 18,
                        Genre = "Akcja"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Battlefield 3",
                        Year = 2011,
                        Description = "Militarny FPS.",
                        Rating = 8.3,
                        PremiereDate = new DateTime(2011, 10, 25),
                        Producer = "EA DICE",
                        Publisher = "Electronic Arts Inc",
                        Pegi = 16,
                        Genre = "FPS"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Call of Duty Black Ops III",
                        Year = 2015,
                        Description = "Futurystyczny FPS.",
                        Rating = 6.3,
                        PremiereDate = new DateTime(2015, 11, 6),
                        Producer = "Treyarch",
                        Publisher = "Activision Blizzard",
                        Pegi = 18,
                        Genre = "FPS"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Dead Space",
                        Year = 2008,
                        Description = "Kosmiczny survival horror.",
                        Rating = 8.6,
                        PremiereDate = new DateTime(2008, 10, 20),
                        Producer = "Visceral Games",
                        Publisher = "Electronic Arts Inc.",
                        Pegi = 18,
                        Genre = "Survival Horror"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Devil May Cry 5",
                        Year = 2019,
                        Description = "Hack and Slash z demonami.",
                        Rating = 8.4,
                        PremiereDate = new DateTime(2019, 3, 8),
                        Producer = "Capcom",
                        Publisher = "Capcom",
                        Pegi = 18,
                        Genre = "Hack and Slash"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Far Cry 5",
                        Year = 2018,
                        Description = "Walka z sektą religijną.",
                        Rating = 7.0,
                        PremiereDate = new DateTime(2018, 3, 27),
                        Producer = "Ubisoft",
                        Publisher = "Ubisoft",
                        Pegi = 18,
                        Genre = "FPS"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "FIFA 19",
                        Year = 2018,
                        Description = "Symulator piłki nożnej.",
                        Rating = 6.1,
                        PremiereDate = new DateTime(2018, 9, 28),
                        Producer = "EA Sports",
                        Publisher = "Electronic Arts Inc.",
                        Pegi = 3,
                        Genre = "Sportowa"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Forza Horizon 3",
                        Year = 2016,
                        Description = "Wyścigi w Australii.",
                        Rating = 9.3,
                        PremiereDate = new DateTime(2016, 9, 27),
                        Producer = "Playground Games",
                        Publisher = "Xbox Game Studios",
                        Pegi = 3,
                        Genre = "Wyścigowa"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Grand Theft Auto 2",
                        Year = 1999,
                        Description = "Klasyczna gra akcji.",
                        Rating = 7.2,
                        PremiereDate = new DateTime(1999, 10, 27),
                        Producer = "DMA Design",
                        Publisher = "Rockstar Games",
                        Pegi = 18,
                        Genre = "Akcja"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Grand Theft Auto V",
                        Year = 2013,
                        Description = "Przestępczy świat Los Santos.",
                        Rating = 9.3,
                        PremiereDate = new DateTime(2015, 4, 14),
                        Producer = "Rockstar Games",
                        Publisher = "Rockstar Games",
                        Pegi = 18,
                        Genre = "Akcja"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Oddworld Abes Oddysee New N Tasty",
                        Year = 2014,
                        Description = "Remake klasycznej platformówki.",
                        Rating = 8.2,
                        PremiereDate = new DateTime(2015, 2, 25),
                        Producer = "Oddworld Inhabitants",
                        Publisher = "Oddworld Inhabitants",
                        Pegi = 7,
                        Genre = "Platformowa"
                    },
                    new KatalogGier.Models.Game
                    {
                        Title = "Resident Evil 2 Remake",
                        Year = 2019,
                        Description = "Remake kultowego survival horroru.",
                        Rating = 8.6,
                        PremiereDate = new DateTime(2019, 1, 25),
                        Producer = "Capcom",
                        Publisher = "Capcom",
                        Pegi = 18,
                        Genre = "Survival Horror"
                    }
                };

                context.Games.AddRange(games);
                context.SaveChanges();
            }
        }
    }
}