using System;
using System.Collections.Generic;

namespace Facturation.Api.Models
{
    public class FactureDto
    {
        public string Numero { get; set; }
        public DateTime DateEmission { get; set; }
        public ClientDto Client { get; set; }
        public IList<DetailFactureDto> Details { get; set; }
        public decimal TotalHT { get; set; }
    }
}
