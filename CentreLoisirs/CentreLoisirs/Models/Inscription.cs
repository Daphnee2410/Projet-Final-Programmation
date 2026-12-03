using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Inscription
    {
        public int IdInscription { get; set; }
        public string NumIdentification { get; set; }
        public int IdSeance { get; set; }
        public decimal Note { get; set; }
    }
}
