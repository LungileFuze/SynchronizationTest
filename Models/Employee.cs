using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace FleetManagement.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }

        public string StudentNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime LastSynced { get; set; }

    }
}
