using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Interfaces
{
    // BusinessId taşıyan entity'leri işaretlemek için
    public interface IHasBusiness
    {
        int BusinessId { get; set; }
    }
}
