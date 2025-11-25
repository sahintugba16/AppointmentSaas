using AppointmentSaaS.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }

        // Foreign Key
        public Guid BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
