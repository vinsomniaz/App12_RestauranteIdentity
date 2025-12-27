using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App12_RestauranteIdentity.Models
{
    public class Venta
    {
        public int Id { get; set; }

        [Required]
        public int PlatoId { get; set; }

        [ForeignKey("PlatoId")]
        public Plato? Plato { get; set; }

        [Range(1, 100)]
        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
