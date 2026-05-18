using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenTorresLisseth.Models
{
    public class Country
    {
        [Key]
        [StringLength(3)]
        public string Code { get; set; } = string.Empty;
        [Required]
        [StringLength(52)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(20)]
        public string Continent { get; set; } = string.Empty;
        [Required]
        [StringLength(26)]
        public string Region { get; set; } = string.Empty;
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SurfaceArea { get; set; }
        public short? IndepYear { get; set; }
        [Required]
        public int Population { get; set; }
        [Column(TypeName = "decimal(3,1)")]
        public decimal? LifeExpectancy { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal? GNP { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal? GNPOld { get; set; }
        [Required]
        [StringLength(45)]
        public string LocalName { get; set; } = string.Empty;
        [Required]
        [StringLength(45)]
        public string GovernmentForm { get; set; } = string.Empty;
        [StringLength(60)]
        public string? HeadOfState { get; set; }
        public int? Capital { get; set; }
        [Required]
        [StringLength(2)]
        public string Code2 { get; set; } = string.Empty;
        [Required]
        [StringLength(10)]
        public string Estado { get; set; } = "Activo";
        public virtual ICollection<City> Cities { get; set; } = new List<City>();
    }
}