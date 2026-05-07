using Backend_PuntoVenta.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

[Table("FACTURA")]
public class Factura
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("CLIENTE_ID")]
    public int? ClienteId { get; set; }

    [Column("FECHA")]
    public DateTime Fecha { get; set; }

    [Column("IVA")]
    public decimal Iva { get; set; }

    [Column("TOTAL")]
    public decimal Total { get; set; }

    [ValidateNever]
    public Cliente? Cliente { get; set; }

    public List<DetalleFactura> Detalle { get; set; } = new();
}