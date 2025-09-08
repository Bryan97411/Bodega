using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsEF6Demo.Models
{
    [Table("PRODUCTO")]
    public class PRODUCTO
    {
        [Key]
        [Column("PRO_CODIGO")]
        public int ProductoId { get; set; }

        [Column("PRO_DESCRIPCION")]
        [Required, StringLength(120)]
        public string Descripcion { get; set; } = string.Empty;

        [Column("PRO_ESTADO")]
        [StringLength(120)]
        public string Estado { get; set; } = string.Empty;

        [Column("PRO_PVP", TypeName = "numeric")] // o "decimal"
        public decimal? PVP { get; set; }

        [Column("PRO_IVA")]
        public int? IVA { get; set; }

    }
}
