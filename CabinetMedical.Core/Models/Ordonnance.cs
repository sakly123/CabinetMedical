using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class Ordonnance
    {
        [Key]
        public int NumOrdnn { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOrdnn { get; set; }

        [StringLength(100)]
        public string NomMedc { get; set; } = string.Empty;

        [StringLength(500)]
        public string FormMedc { get; set; } = string.Empty;

        // Clé étrangère
        public int NumCons { get; set; }

        // Navigation
        public Consultation? Consultation { get; set; }
    }
}