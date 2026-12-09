using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Adherent
    {
        public string NumeroIdentification { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Adresse { get; set; }
        public DateTime DateNaissance { get; set; }
        public int Age { get; set; }

        public string ToString()
        {
            return $"{NumeroIdentification};{Nom};{Prenom};{Adresse};{DateNaissance:yyyy-MM-dd};{Age}";
        }

        public int? Note { get; set; }
    }

}
