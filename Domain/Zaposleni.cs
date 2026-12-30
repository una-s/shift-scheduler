using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public abstract class Zaposleni
    {
        public int IdZaposleni { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public DateOnly DatumRodjenja { get; set; }
        public VrstaZaposlenog Vrsta { get; protected set; }
        public int IdRestoran { get; set; }
        public Restoran? Restoran { get; set; }
        public Nalog? Nalog { get; set; }
        public List<Obuka> Obuke { get; set; } = [];
        public List<Dodela> Dodele { get; set; } = [];
    }
}
