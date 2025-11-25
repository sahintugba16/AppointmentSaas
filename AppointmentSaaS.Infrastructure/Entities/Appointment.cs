using AppointmentSaaS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // Foreign Keys
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public Guid ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public Guid StaffId { get; set; }
        public Staff Staff { get; set; } = null!;

        public Guid BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        // Status
        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
    }
}
