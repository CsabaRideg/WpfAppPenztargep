using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPenztargep.Models
{
    public enum EFizetesiMod { Bankkartya, Keszpenz };

    public class Tetel
    {
        DateTime idopont;
        int osszeg;

        EFizetesiMod fizmod;

        public Tetel(int osszeg, EFizetesiMod fizetesiMod)
        {
            this.osszeg = osszeg;
            this.fizmod = fizetesiMod;
            this.idopont = DateTime.Now;

        }

        public DateTime Idopont { get => idopont; }
        public int Osszeg { get => osszeg; }
        public EFizetesiMod FizetesiMod { get => fizmod; }
    }
}
