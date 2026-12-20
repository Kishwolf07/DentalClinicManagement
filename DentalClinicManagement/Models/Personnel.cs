
    using System.ComponentModel.DataAnnotations;

    namespace DentalClinicManagement.Models
    {
        public class Personnel
        {
            [Key]
            public int PersonnelId { get; set; }

            [Required]
            public string FullName { get; set; } = string.Empty;

            public string? ContactNumber { get; set; }

            public string? Address { get; set; }

            [Required]
            public string Position { get; set; } = string.Empty;

            public string? DutyDays { get; set; }

            public TimeSpan? StartTime { get; set; }

            public TimeSpan? EndTime { get; set; }

            public DateTime DateRegistered { get; set; } = DateTime.Now;

            public bool IsActive { get; set; } = true;
        }
    }
