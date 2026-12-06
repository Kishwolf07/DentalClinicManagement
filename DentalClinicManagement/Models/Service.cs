using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class Service
    {
        [Key]
        public int ServiceId { get; set; }

        [Required(ErrorMessage ="Service Name is required.")]
        [StringLength(150)]
        public string ServiceName { get; set; } = string.Empty;

        [Precision(10, 2)]
        [Range(typeof(decimal), "0", "99999999.99",
            ErrorMessage = "Please enter a valid service cost.")]
        public decimal ServiceCost { get; set; }


        public string? ServiceDescription { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

