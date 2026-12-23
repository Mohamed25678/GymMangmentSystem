using GymMangmentSystemDemo_02.Entites.identity;
using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystemDemo_02.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task  SeedIdentityAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole>roleManager,ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SupperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Khaled",
                    LastName="Ahmed",
                    Email="KhaledAhmed223@gmail.com",
                    UserName="Khaled_Ahmed",
                    PhoneNumber="01032831986",
                };

                var Admin01 = new ApplicationUser()
                {
                    FirstName = "Mohamed",
                    LastName = "Abdelzaher",
                    Email = "MohamedAbdelzaher22@gmail.com",
                    UserName = "Mohamed_Abdelzaher",
                    PhoneNumber = "01032831986",
                };
                var Admin02 = new ApplicationUser()
                {
                    FirstName = "Ahmed",
                    LastName = "Ali",
                    Email = "AhmedAli12@gmail.com",
                    UserName = "Ahmed",
                    PhoneNumber = "01032831986",
                };
                var result = await userManager.CreateAsync(SuperAdmin, "P@ssw@rd");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(SuperAdmin,"SuperAdmin");

                var result01 = await userManager.CreateAsync(Admin01, "P@ssw@rd");

                if (result01.Succeeded)
                    await userManager.AddToRoleAsync(Admin01, "Admin01");

                var result02 = await userManager.CreateAsync(Admin02, "P@ssw@rd");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(Admin02, "Admin02");

                logger.LogInformation($"Users and Roles Success to Seeded");
            }

        }

        }
    }

