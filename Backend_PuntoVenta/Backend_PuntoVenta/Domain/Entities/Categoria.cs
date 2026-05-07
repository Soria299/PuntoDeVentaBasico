using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CATEGORIAS")]
public class Categoria
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("NOMBRE")]
    public string Nombre { get; set; }
}