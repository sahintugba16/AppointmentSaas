using AppointmentSaaS.Core.Entities;
using AppointmentSaaS.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Data
{
    public static class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!context.Businesses.Any())
            {
                var business = new Business
                {
                    Id = Guid.NewGuid(),
                    Name = "Demo Kuaför",
                    Sector = "Kuaför",
                    Address = "İstanbul",
                    Phone = "05550000000",
                    Email = "demo@kuafor.com"
                };

                context.Businesses.Add(business);

                var staff = new Staff
                {
                    Id = Guid.NewGuid(),
                    FullName = "Ayşe Yılmaz",
                    Role = "Staff",
                    Business = business
                };
                context.Staff.Add(staff);

                var service = new Service
                {
                    Id = Guid.NewGuid(),
                    Name = "Saç Kesimi",
                    DurationMinutes = 30,
                    Price = 100,
                    Business = business
                };
                context.Services.Add(service);

                var customer = new Customer
                {
                    Id = Guid.NewGuid(),
                    FullName = "Ahmet Demir",
                    Phone = "05551112233",
                    Business = business
                };
                context.Customers.Add(customer);

                await context.SaveChangesAsync();
            }
        }
    }

}
