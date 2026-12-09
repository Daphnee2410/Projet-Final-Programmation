
namespace CentreLoisirs.Models
{
    internal class PrixMoyenActiviteParticipant
    {
        public string NomActivite { get; set; }
        public string NumeroAdherent { get; set; }
        public string Prenom { get; set; }
        public string NomAdherent { get; set; }
        public decimal PrixMoyen { get; set; }

        // Méthode qui retourne le nom complet du participant
        public string NomComplet
        {
            get { return Prenom + " " + NomAdherent; }
        }

        // Méthode qui retourne le prix moyen avec deux décimales
        public string PrixMoyenFormate
        {
            get { return PrixMoyen.ToString("F2") + " $"; }
        }
    }
}
