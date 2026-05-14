using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CabinetMedical.Core.Models
{
    public class Patient
    {
        [Key]
        public int NumPat { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string NomPat { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(100)]
        public string PrenPat { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateNaissancePat { get; set; }

        [StringLength(1)]
        public string SexPat { get; set; } = string.Empty;

        [StringLength(200)]
        public string AddrPat { get; set; } = string.Empty;

        [Phone]
        public string NumTel { get; set; } = string.Empty;

        public int CodeApci { get; set; }

        // Navigation properties
        public ICollection<RDV> RDVs { get; set; } = new List<RDV>();
        public Consultation? Consultation { get; set; }
        public Assurance? Assurance { get; set; }
        public Certificat? Certificat { get; set; }
    }
}