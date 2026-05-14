using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class Assurance
    {
        [Key]
        public int NumMatPat { get; set; }

        [Required]
        [StringLength(50)]
        public string TypeCans { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DateValCans { get; set; }

        // Clé étrangère
        public int NumPat { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
    }
}