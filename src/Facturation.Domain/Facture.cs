using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Facturation.Domain
{
    /// <summary>
    /// Facture contenant un client et une liste de details.
    /// </summary>
    public class Facture
    {
        private string _numero;
        private DateTime _dateEmission;
        private Client _client;
        private readonly List<DetailFacture> _details;

        public Facture(string numero, DateTime dateEmission, Client client)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            _numero = numero;
            _dateEmission = dateEmission;
            _client = client;
            _details = new List<DetailFacture>();
        }

        public string Numero
        {
            get => _numero;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _numero = value;
            }
        }

        public DateTime DateEmission
        {
            get => _dateEmission;
            set => _dateEmission = value;
        }

        public Client Client
        {
            get => _client;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _client = value;
            }
        }

        public IList<DetailFacture> Details => new ReadOnlyCollection<DetailFacture>(_details);

        public void AjouterDetail(DetailFacture detail)
        {
            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            _details.Add(detail);
        }

        public decimal TotalHT
        {
            get
            {
                decimal total = 0;

                foreach (DetailFacture detail in _details)
                {
                    total += detail.TotalLigne;
                }

                return total;
            }
        }
    }
}
