using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class Service
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }

        // Foreign Key
        public Guid BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
