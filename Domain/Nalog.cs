using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Nalog : IdentityUser<int>
    {
        public int IdZaposleni { get; set; }
        public Zaposleni? Zaposleni { get; set; }
    }
}
