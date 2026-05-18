using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenTorresLisseth.Models
{
    public class City
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(35)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string District { get; set; } = string.Empty;

        [Required]
        public int Population { get; set; }

        [Required]
        [StringLength(10)]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("CountryCode")]
        public virtual Country? Country { get; set; }
    }
}