using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend_PuntoVenta.Domain.Entities
{
    [Table("PRODUCTOS")]
    public class Producto
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("PRECIO")]
        public decimal Precio { get; set; }

        [Column("STOCK")]
        public int Stock { get; set; }

        [Column("CATEGORIA_ID")] 
        public int? CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}