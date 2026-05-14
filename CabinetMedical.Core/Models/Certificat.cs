using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class Certificat
    {
        [Key]
        public int NumCart { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateCart { get; set; }

        [StringLength(500)]
        public string ComCart { get; set; } = string.Empty;

        public int NomJour { get; set; }

        // Clé étrangère
        public int NumPat { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
    }
}