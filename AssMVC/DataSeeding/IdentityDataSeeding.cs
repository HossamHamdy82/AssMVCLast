using Microsoft.AspNetCore.Identity;
using MVC_project.Entities;

namespace MVC_project.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager, 
            UserManager<ApplicationUser> userManager , ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Super",
                    LastName = "Admin",
                    UserName = "GymSuperAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01054678770"
                };
                var Admin = new ApplicationUser()
                {
                    FirstName = "Normal",
                    LastName = "Admin",
                    UserName = "GymNormalAdmin",
                    Email = "newAdmin@gym.com",
                    PhoneNumber = "01154678756"
                };
                var User = new ApplicationUser()
                {
                    FirstName = "Hossam",
                    LastName = "Hamdy",
                    UserName = "HossamHamdy",
                    Email = "lihossam912@gmail.com",
                    PhoneNumber = "01054678770"
                };
                var result01 = await userManager.CreateAsync(superAdmin, "P@ssWord12");
                if(result01.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                }
                var result02 = await userManager.CreateAsync(Admin, "Ihf#09112003");
                if (result02.Succeeded)
                {
                    await userManager.AddToRoleAsync(Admin, "Admin");
                }
                var result03 = await userManager.CreateAsync(User, "Hh@01012143396");
                if (result03.Succeeded)
                {
                    await userManager.AddToRoleAsync(User, "Admin");
                }
                logger.LogInformation("Identity Users seeded");
            }
        }
    }
}
