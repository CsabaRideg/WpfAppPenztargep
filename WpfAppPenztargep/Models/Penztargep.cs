using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPenztargep.Models
{


    public class Penztargep
    {

        string id;
        List<Tetel> tetelek;

        //public int TetelekSzama()
        //{
        //    return tetelek.Count();
        //}


        public int TetelekSzama => tetelek.Count();


        public int NapiForgalom => tetelek.Sum(t => t.Osszeg);
        public int NapiKeszpenzesForgalom => tetelek.Where(t => t.FizetesiMod == EFizetesiMod.Keszpenz).Sum(t => t.Osszeg);
        public int NapiBankartyasForgalom => tetelek.Where(t => t.FizetesiMod == EFizetesiMod.Bankkartya).Sum(t => t.Osszeg);

        public List<Tetel> Tetelek { get => tetelek; }

        public Penztargep(string id)
        {
            this.id = id;
            tetelek = new List<Tetel>();
        }



        public void Rogzit(int osszeg, EFizetesiMod fizmod)
        {
            if (osszeg == 0)
            {
                throw new ArgumentException("Üsszeg nélkül nem lehet rögzíteni!");
            }
            Tetel ujtetel;
            ujtetel = new Tetel(osszeg, fizmod);
            tetelek.Add(ujtetel);

            //tetelek.Add(new Tetel(osszeg, fizmod));

        }

        //

        public List<string> GetCSVLine()
        {
            List<string> csv = new List<string>();
            foreach (var item in tetelek)
            {
                string fizmod = item.FizetesiMod == EFizetesiMod.Bankkartya ? "Bankkártya" : "Készpénz";
                csv.Add($"{item.Idopont} - {item.Osszeg} Ft ({fizmod})");
            }
            return csv;
        }
    }
}
