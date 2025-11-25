using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Interfaces
{
    public interface ITenantProvider
    {
        int? CurrentBusinessId { get; }
    }
}
