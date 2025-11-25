using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "Admin"; // Admin, Staff, Customer

        // Foreign Key
        public Guid BusinessId { get; set; }
        public Business Business { get; set; } = null!;
    }
}
