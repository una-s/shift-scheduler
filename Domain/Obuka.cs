using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Obuka
    {
        public int IdZaposleni { get; set; }
        public int IdRestoran { get; set; }
        public int IdStanica { get; set; }
        public DateOnly DatumObuke { get; set; }
        public Zaposleni? Zaposleni { get; set; }
        public Stanica? Stanica { get; set; }
    }
}
