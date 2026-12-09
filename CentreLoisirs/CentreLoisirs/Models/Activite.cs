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
        public decimal NoteMoyenne { get; set; }
    

        public string NoteMoyenneFormatee
        {
            get { return NoteMoyenne.ToString("F1"); }
        }

        public string CoutOrganisationFormate
        {
            get { return CoutOrganisation.ToString("F2"); }
        }

        public string PrixVenteFormate
        {
            get { return PrixVente.ToString("F2"); }
        }

        public string ToString()
        {
            return $"{IdActivite};{Nom};{ImageUrl};{CoutOrganisation};{PrixVente};{IdCategorie};{NomCategorie};{NoteMoyenne}";
        }

    }
}

