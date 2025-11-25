using AppointmentSaaS.Infrastructure.Interfaces;

namespace AppointmentSaaS.Infrastructure.Tenancy
{
    // Geliştirme için sabit değer. Sonra claims/subdomain'den alacağız.
    public class DebugTenantProvider : ITenantProvider
    {
        public int? CurrentBusinessId => 1;
    }
}