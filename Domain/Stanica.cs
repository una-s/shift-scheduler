using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Stanica
    {
        public int IdRestoran { get; set; }
        public int IdStanica { get; set; }
        public string Naziv { get; set; } = "";
        public Restoran? Restoran { get; set; }
    }
}
