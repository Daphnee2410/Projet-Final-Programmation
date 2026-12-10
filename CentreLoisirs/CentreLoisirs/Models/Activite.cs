
using System;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CentreLoisirs.Models
{
    internal class Activite
    {
        public string Nom { get; set; }
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public string NomType { get; set; }
        public decimal NoteMoyenne { get; set; }

        public string ImageUrl { get; set; }
        public BitmapImage Image { get; set; }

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

        // Méthode qui transforme une activité en texte pour le CSV
        public override string ToString()
        {
            return $"{Nom};{CoutOrganisation};{PrixVente};{NomType};{NoteMoyenne}";
        }
    }
}
