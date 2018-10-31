using System;

namespace Facturation.Domain
{
    /// <summary>
    /// Representation simple d'un client.
    /// </summary>
    public class Client
    {
        private string _identifiant;
        private string _nom;
        private string _email;

        public Client(string identifiant, string nom, string email)
        {
            if (string.IsNullOrEmpty(identifiant))
            {
                throw new ArgumentNullException(nameof(identifiant));
            }

            if (string.IsNullOrEmpty(nom))
            {
                throw new ArgumentNullException(nameof(nom));
            }

            _identifiant = identifiant;
            _nom = nom;
            _email = email;
        }

        public string Identifiant
        {
            get => _identifiant;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _identifiant = value;
            }
        }

        public string Nom
        {
            get => _nom;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _nom = value;
            }
        }

        public string Email
        {
            get => _email;
            set => _email = value;
        }
    }
}
