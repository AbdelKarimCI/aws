using System.ComponentModel.DataAnnotations;

namespace Facturation.Data.Entities
{
    public class DetailEntity
    {
        public int DetailId { get; set; }

        [Required]
        public int FactureId { get; set; }

        [Required]
        public int ProduitId { get; set; }

        [Required]
        [StringLength(50)]
        public string ProduitReference { get; set; }

        [Required]
        [StringLength(100)]
        public string Designation { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal PrixUnitaire { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantite { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal TotalLigne { get; set; }

        [Required]
        public virtual FactureEntity Facture { get; set; }

        [Required]
        public virtual ProduitEntity Produit { get; set; }
    }
}
