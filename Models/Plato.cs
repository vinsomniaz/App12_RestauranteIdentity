using System.ComponentModel.DataAnnotations;

namespace App12_RestauranteIdentity.Models
{
    public class Plato
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }  = string.Empty;

        [Range(1, 500)]
        public decimal Precio { get; set; }

        public bool Disponible { get; set; } = true;
    }
}
