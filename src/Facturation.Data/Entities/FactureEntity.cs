using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Facturation.Data.Entities
{
    public class FactureEntity
    {
        public FactureEntity()
        {
            Details = new HashSet<DetailEntity>();
        }

        public int FactureId { get; set; }

        [Required]
        [StringLength(50)]
        public string Numero { get; set; }

        [Required]
        public DateTime DateEmission { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal TotalHT { get; set; }

        [Required]
        public virtual ClientEntity Client { get; set; }

        public virtual ICollection<DetailEntity> Details { get; set; }
    }
}
