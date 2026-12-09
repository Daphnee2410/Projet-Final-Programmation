using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class StatistiqueActivite
    {
        public string NomActivite { get; set; }
        public int NombreParticipants { get; set; }
        public decimal NoteMoyenne { get; set; }
    }
}