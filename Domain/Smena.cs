using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Smena
    {
        public int IdSmena { get; set; }
        public DateOnly Datum { get; set; }
        public TimeOnly Pocetak { get; set; }
        public TimeOnly Kraj { get; set; }
        public TimeSpan Trajanje => Kraj - Pocetak;   // računa se, ne čuva se
        public int IdRestoran { get; set; }
        public Restoran? Restoran { get; set; }
        public List<Dodela> Dodele { get; set; } = [];
    }
}
