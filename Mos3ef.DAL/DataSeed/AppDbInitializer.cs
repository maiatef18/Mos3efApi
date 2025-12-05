using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Mos3ef.DAL.Database;
using Mos3ef.DAL.Enum;
using Mos3ef.DAL.Models;

namespace Mos3ef.DAL.DataSeed
{
    public static class AppDbInitializer
    {
        // Seed Admin
        public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Hospital", "Patient" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            string adminEmail = "admin@mos3ef.com";
            string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        // Seed Hospitals and Services
        public static async Task SeedHospitalsAndServicesAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            if (!context.Hospitals.Any())
            {
                // Hospital users
                var hospitalUser1 = new ApplicationUser { UserName = "hospital1@mos3ef.com", Email = "hospital1@mos3ef.com", EmailConfirmed = true };
                var hospitalUser2 = new ApplicationUser { UserName = "hospital2@mos3ef.com", Email = "hospital2@mos3ef.com", EmailConfirmed = true };

                await userManager.CreateAsync(hospitalUser1, "Hospital@123");
                await userManager.AddToRoleAsync(hospitalUser1, "Hospital");
                await userManager.CreateAsync(hospitalUser2, "Hospital@123");
                await userManager.AddToRoleAsync(hospitalUser2, "Hospital");

                var hospitals = new List<Hospital>
                {
                    new Hospital
                    {
                        Name = "مستشفى الرحمة",
                        Description = "مستشفى يقدم خدمات طبية متكاملة",
                        Location = "القاهرة",
                        Address = "شارع الرحمة، القاهرة",
                        Phone_Number = "+201234567890",
                        Website = "https://www.rahma.com",
                        Region = "المنطقة المركزية",
                        Latitude = 30.05,
                        Longitude = 31.25,
                        UserId = hospitalUser1.Id,
                        Services = new List<Service>
                        {
                            new Service { Name = "قسم الطوارئ", Description = "خدمات الطوارئ السريعة للمرضى", Price = 500, Category = CategoryType.EmergencyRoom, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "العناية المركزة", Description = "رعاية مركزة للمرضى الحرجة", Price = 1000, Category = CategoryType.ICU, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "الحضانة", Description = "رعاية الأطفال حديثي الولادة", Price = 800, Category = CategoryType.NICU, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "بنك الدم", Description = "خدمات الدم لجميع الحالات الطارئة", Price = 300, Category = CategoryType.BloodBank, Availability="طوال الأسبوع", Working_Hours="9ص - 6م" }
                        }
                    },
                    new Hospital
                    {
                        Name = "مستشفى الشفاء",
                        Description = "مستشفى متعدد التخصصات",
                        Location = "الإسكندرية",
                        Address = "شارع الشفاء، الإسكندرية",
                        Phone_Number = "+201234567891",
                        Website = "https://www.shifa.com",
                        Region = "المنطقة الشمالية",
                        Latitude = 31.20,
                        Longitude = 29.95,
                        UserId = hospitalUser2.Id,
                        Services = new List<Service>
                        {
                            new Service { Name = "قسم الطوارئ", Description = "خدمات الطوارئ السريعة للمرضى", Price = 450, Category = CategoryType.EmergencyRoom, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "العناية المركزة", Description = "رعاية مركزة للمرضى الحرجة", Price = 950, Category = CategoryType.ICU, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "الحضانة", Description = "رعاية الأطفال حديثي الولادة", Price = 750, Category = CategoryType.NICU, Availability="طوال الأسبوع", Working_Hours="24 ساعة" },
                            new Service { Name = "بنك الدم", Description = "خدمات الدم لجميع الحالات الطارئة", Price = 350, Category = CategoryType.BloodBank, Availability="طوال الأسبوع", Working_Hours="9ص - 6م" }
                        }
                    }
                };

                await context.Hospitals.AddRangeAsync(hospitals);
                await context.SaveChangesAsync();
            }
        }
    }
}
