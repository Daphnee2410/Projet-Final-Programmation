using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class MoyenneParticipantsMois
    {
        public int Annee { get; set; }
        public int Mois { get; set; }
        public decimal MoyenneParticipants { get; set; }

        // Méthode qui retourne le nom du mois
        public string NomMois
        {
            get
            {
                string[] mois =
                {
                    "Janvier", "Février", "Mars", "Avril",
                    "Mai", "Juin", "Juillet", "Août",
                    "Septembre", "Octobre", "Novembre", "Décembre"
                };

                return mois[Mois - 1] + " " + Annee;
            }
        }

        // Méthode qui retourne la moyenne avec deux décimales
        public string MoyenneFormatee
        {
            get { return MoyenneParticipants.ToString("F1"); }
        }
    }
}
