using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class Consultation
    {
        [Key]
        public int NumCons { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateCons { get; set; }

        [StringLength(500)]
        public string DaigCons { get; set; } = string.Empty;

        // Clé étrangère
        public int NumPat { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
        public Ordonnance? Ordonnance { get; set; }
    }
}