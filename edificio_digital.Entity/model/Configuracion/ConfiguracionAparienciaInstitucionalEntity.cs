using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace edificio_digital.Entity.Model;

[Table("configuracion_apariencia", Schema = "sistema")]
public class ConfiguracionAparienciaInstitucionalEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("modo_oscuro")]
    public bool ModoOscuro { get; set; }

    [Column("boton_primario")]
    [MaxLength(7)]
    public string BotonPrimario { get; set; } = "#c62828";

    [Column("boton_hover")]
    [MaxLength(7)]
    public string BotonHover { get; set; } = "#8e1c1c";

    [Column("tabla_encabezado_fondo")]
    [MaxLength(7)]
    public string TablaEncabezadoFondo { get; set; } = "#1a2744";

    [Column("tabla_encabezado_texto")]
    [MaxLength(7)]
    public string TablaEncabezadoTexto { get; set; } = "#f8fafc";

    [Column("tabla_fila_alterna")]
    [MaxLength(7)]
    public string TablaFilaAlterna { get; set; } = "#eef1f6";

    [Column("tabla_fila_hover")]
    [MaxLength(7)]
    public string TablaFilaHover { get; set; } = "#ffebee";

    [Column("fondo_superficie")]
    [MaxLength(7)]
    public string FondoSuperficie { get; set; } = "#f4f6fa";

    [Column("modificado_en")]
    public DateTime? ModificadoEn { get; set; }

    [Column("modificado_por_usuario_id")]
    public Guid? ModificadoPorUsuarioId { get; set; }
}
