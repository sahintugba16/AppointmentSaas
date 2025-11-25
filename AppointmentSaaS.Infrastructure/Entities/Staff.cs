using AppointmentSaaS.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Core.Entities
{
    public class Staff
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = "Staff";
        public string? Phone { get; set; }

        // Foreign Key
        public Guid BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
