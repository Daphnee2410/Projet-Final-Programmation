namespace CentreLoisirs.Models
{
    internal class StatistiqueActivite
    {
        public string NomActivite { get; set; }
        public int NombreParticipants { get; set; }
        public decimal NoteMoyenne { get; set; }

        public string ParticipantsFormate
        {
            get { return "Participants : " + NombreParticipants; }
        }

        public string NoteMoyenneFormatee
        {
            get { return NoteMoyenne.ToString("F1") + " / 5"; }
        }
    }
}