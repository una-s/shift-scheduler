using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Potreba
    {
        public int IdPotreba { get; set; }
        public int PotrebanBroj { get; set; }
        public TimeOnly Pocetak { get; set; }
        public TimeOnly Kraj { get; set; }
        public DayOfWeek DanUNedelji { get; set; }
        public int IdRestoran { get; set; }
        public int IdStanica { get; set; }
        public Stanica? Stanica { get; set; }
    }
}
