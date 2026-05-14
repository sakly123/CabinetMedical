using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Core.Models
{
    public class APCI
    {
        [Key]
        public int NumApci { get; set; }

        [Required]
        [StringLength(100)]
        public string NomDoct { get; set; } = string.Empty;

        [StringLength(100)]
        public string SpcDoct { get; set; } = string.Empty;

        public int TelCab { get; set; }

        [StringLength(300)]
        public string DescpApci { get; set; } = string.Empty;

        public int CodApci { get; set; }
        public int NumMat { get; set; }

        // Navigation
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    }
}