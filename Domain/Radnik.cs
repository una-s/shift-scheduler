using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Radnik : Zaposleni
    {
        public Radnik() => Vrsta = VrstaZaposlenog.Radnik;
        public Zvanje Zvanje { get; set; }
    }
}
