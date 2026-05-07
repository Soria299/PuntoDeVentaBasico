using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Backend_PuntoVenta.Domain.Entities
{
    [Table("DETALLE_FACTURA")]
    public class DetalleFactura
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("FACTURA_ID")]
        public int FacturaId { get; set; }

        [Column("PRODUCTO_ID")]
        public int ProductoId { get; set; }

        [Column("CANTIDAD")]
        public int Cantidad { get; set; }

        [Column("PRECIO")]
        public decimal Precio { get; set; }

        [ValidateNever]
        public string? Nombre { get; set; }

        [ValidateNever]
        public Producto? Producto { get; set; }
    }
}