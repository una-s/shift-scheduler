using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Restoran
    {
        public int IdRestoran { get; set; }
        public string Naziv { get; set; } = "";
        public string Adresa { get; set; } = "";
        public List<Stanica> Stanice { get; set; } = [];
        public List<Zaposleni> Zaposleni { get; set; } = [];
        public List<Smena> Smene { get; set; } = [];
    }
}
