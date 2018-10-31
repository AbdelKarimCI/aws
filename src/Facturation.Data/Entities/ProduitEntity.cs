using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Facturation.Data.Entities
{
    public class ProduitEntity
    {
        public ProduitEntity()
        {
            Details = new HashSet<DetailEntity>();
        }

        public int ProduitId { get; set; }

        [Required]
        [StringLength(50)]
        public string Reference { get; set; }

        [Required]
        [StringLength(100)]
        public string Designation { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal PrixUnitaire { get; set; }

        public virtual ICollection<DetailEntity> Details { get; set; }
    }
}
