using System;

namespace Facturation.Domain
{
    /// <summary>
    /// Representation simple d'un produit vendable.
    /// </summary>
    public class Produit
    {
        private string _reference;
        private string _designation;
        private decimal _prixUnitaire;

        public Produit(string reference, string designation, decimal prixUnitaire)
        {
            if (string.IsNullOrEmpty(reference))
            {
                throw new ArgumentNullException(nameof(reference));
            }

            if (string.IsNullOrEmpty(designation))
            {
                throw new ArgumentNullException(nameof(designation));
            }

            if (prixUnitaire < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(prixUnitaire), "Le prix doit etre positif.");
            }

            _reference = reference;
            _designation = designation;
            _prixUnitaire = prixUnitaire;
        }

        public string Reference
        {
            get => _reference;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _reference = value;
            }
        }

        public string Designation
        {
            get => _designation;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _designation = value;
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
    }
}
