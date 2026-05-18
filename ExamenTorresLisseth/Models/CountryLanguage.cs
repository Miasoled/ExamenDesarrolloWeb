using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenTorresLisseth.Models
{
    public class CountryLanguage
    {
        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Language { get; set; } = string.Empty;

        [Required]
        [StringLength(1)]
        public string IsOfficial { get; set; } = "F"; 

        [Required]
        [Column(TypeName = "decimal(4,1)")]
        public decimal Percentage { get; set; }

        [Required]
        [StringLength(10)]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("CountryCode")]
        public virtual Country? Country { get; set; }
    }
}