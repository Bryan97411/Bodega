using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsEF6Demo.Models
{
    [Table("BODEGA")]
    public class BODEGA
    {
        [Key]
        [Column("BOD_CODIGO")]
        public int ProductoId { get; set; }

        [Column("BOD_DESCRIPCION")]
        [Required, StringLength(120)]
        public string Descripcion { get; set; } = string.Empty;

        [Column("BOD_UBICACION")]
        [StringLength(120)]
        public string Ubicacion { get; set; } = string.Empty;

        [Column("BOD_RESPONSABLE")]
        [StringLength(120)]
        public string Responsable { get; set; } = string.Empty;
    }
}
