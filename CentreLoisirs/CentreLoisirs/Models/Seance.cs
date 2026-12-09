using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Seance
    {
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }

        public string NomActivite { get; set; }

        public DateTime DateHeureDebut { get; set; }
        public DateTime DateHeureFin { get; set; }

        public int PlacesMax { get; set; }
        public int PlacesDisponibles { get; set; }

        public int NombreParticipants { get; set; }
        public decimal NoteMoyenne { get; set; }
    }
}