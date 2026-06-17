using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace edificio_digital.Entity.Model;

[Table("sedes", Schema = "estructura")]
public class Sede
{
    [Key]
    public Guid Id { get; set; }

    [Column("codigo")]
    [MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Column("nombre")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Column("direccion")]
    [MaxLength(250)]
    public string? Direccion { get; set; }

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Column("creado_en")]
    public DateTime? CreadoEn { get; set; }

    [Column("creado_por_usuario_id")]
    public Guid? CreadoPorUsuarioId { get; set; }

    [Column("modificado_en")]
    public DateTime? ModificadoEn { get; set; }

    [Column("modificado_por_usuario_id")]
    public Guid? ModificadoPorUsuarioId { get; set; }

    public virtual ICollection<Edificio> Edificios { get; set; } = [];
    public virtual ICollection<Dependencia> Dependencias { get; set; } = [];
}
