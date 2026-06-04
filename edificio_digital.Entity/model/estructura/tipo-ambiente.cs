using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace edificio_digital.Entity.Model;

[Table("tipos_ambiente", Schema = "estructura")]
public class TipoAmbiente
{
    [Key]
    public Guid Id { get; set; }

    [Column("codigo")]
    [MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Column("nombre")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
