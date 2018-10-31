using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Facturation.Data.Entities
{
    public class ClientEntity
    {
        public ClientEntity()
        {
            Factures = new HashSet<FactureEntity>();
        }

        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Identifiant { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public virtual ICollection<FactureEntity> Factures { get; set; }
    }
}
