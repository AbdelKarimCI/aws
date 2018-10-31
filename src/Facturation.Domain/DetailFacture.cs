using System;

namespace Facturation.Domain
{
    /// <summary>
    /// Detail d'une facture : produit et quantite facturee.
    /// </summary>
    public class DetailFacture
    {
        private Produit _produit;
        private int _quantite;
        private decimal _prixUnitaire;

        public DetailFacture(Produit produit, int quantite)
            : this(produit, quantite, produit == null ? 0 : produit.PrixUnitaire)
        {
        }

        public DetailFacture(Produit produit, int quantite, decimal prixUnitaire)
        {
            if (produit == null)
            {
                throw new ArgumentNullException(nameof(produit));
            }

            if (quantite <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantite), "La quantite doit etre superieure a zero.");
            }

            if (prixUnitaire < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(prixUnitaire), "Le prix doit etre positif.");
            }

            _produit = produit;
            _quantite = quantite;
            _prixUnitaire = prixUnitaire;
        }

        public Produit Produit
        {
            get => _produit;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _produit = value;
            }
        }

        public int Quantite
        {
            get => _quantite;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "La quantite doit etre superieure a zero.");
                }

                _quantite = value;
            }
        }

        public decimal PrixUnitaire
        {
            get => _prixUnitaire;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Le prix doit etre positif.");
                }

                _prixUnitaire = value;
            }
        }

        public decimal TotalLigne => _prixUnitaire * _quantite;
    }
}
