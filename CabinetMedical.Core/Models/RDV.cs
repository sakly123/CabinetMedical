using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class RDV
    {
        [Key]
        public int NumRdv { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateRdv { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public DateTime HeurRdv { get; set; }

        [StringLength(200)]
        public string ValRdv { get; set; } = string.Empty;

        // Clé étrangère
        public int NumPat { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
    }
}