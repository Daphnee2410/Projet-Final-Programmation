using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Seance
    {
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }
        public short Date_heure_debut { get; set; }
        public short Date_heure_fin { get; set; }
        public int PlaceMax { get; set; }
        public int PlaceDispo { get; set; }
    }
}
