using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class MenadzerSmene : Zaposleni
    {
        public MenadzerSmene() => Vrsta = VrstaZaposlenog.MenadzerSmene;
        public DateOnly MenadzerOd { get; set; }
    }
}
