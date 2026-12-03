using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Activite
    {
        public int IdActivite { get; set; }
        public string Nom {  get; set; }
        public string ImageUrl { get; set; }
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public int IdCategorie { get; set; }
        public string NomCategorie { get; set; }
    }
}
