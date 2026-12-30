using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Dodela
    {
        public int IdSmena { get; set; }
        public int IdZaposleni { get; set; }
        public int IdRestoran { get; set; }
        public int IdStanica { get; set; }
        public Smena? Smena { get; set; }
        public Zaposleni? Zaposleni { get; set; }
        public Stanica? Stanica { get; set; }
    }
}
