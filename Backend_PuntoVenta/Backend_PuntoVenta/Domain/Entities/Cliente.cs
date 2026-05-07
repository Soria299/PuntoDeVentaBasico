using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENTES")]
public class Cliente
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("NOMBRE")]
    public string Nombre { get; set; }

    [Column("APELLIDO")]
    public string Apellido { get; set; }

    [Column("TELEFONO")]
    public string Telefono { get; set; }

    [Column("DIRECCION")]
    public string Direccion { get; set; }

    [Column("CORREO")]
    public string Correo { get; set; }
}