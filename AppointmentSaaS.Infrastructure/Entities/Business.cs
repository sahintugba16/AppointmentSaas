using AppointmentSaaS.Core.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentSaaS.Infrastructure.Entities
{
    public class Business
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage = "Business name is required")]
        [StringLength(100, ErrorMessage = "Business name cannot exceed 100 characters")]
        public string Name { get; set; } = null!;
        
        [Required(ErrorMessage = "Sector is required")]
        [StringLength(50, ErrorMessage = "Sector cannot exceed 50 characters")]
        public string Sector { get; set; } = null!;
        
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }
        
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? Phone { get; set; }
        
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string? Email { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Service> Services { get; set; } = new List<Service>();
        public ICollection<Staff> Staff { get; set; } = new List<Staff>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
