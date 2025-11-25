using AppointmentSaaS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}
