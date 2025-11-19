using System;

namespace MosaicManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Enums.UserRole Role { get; set; } // Явно указываем namespace
        public int? EmployeeId { get; set; }
        public int? PartnerId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}