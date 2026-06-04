using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace edificio_digital.Entity.Model;

[Table("ambiente_equipamiento", Schema = "estructura")]
public class AmbienteEquipamiento
{
    [Key]
    public Guid Id { get; set; }

    [Column("ambiente_id")]
    public Guid AmbienteId { get; set; }

    [Column("tipo_equipo_id")]
    public Guid TipoEquipoId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    public virtual Ambiente Ambiente { get; set; } = null!;
    public virtual TipoEquipo TipoEquipo { get; set; } = null!;
}
