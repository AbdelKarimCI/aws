namespace Facturation.Api.Models
{
    public class DetailFactureDto
    {
        public ProduitDto Produit { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
        public decimal TotalLigne { get; set; }
    }
}
