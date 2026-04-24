using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pal_adrian_mark_gyakorlati_munka_auto
{
    internal class Auto1
    {
        public Auto1(string marka, string tipus, int gyartasi_ev, int uzemanyag_fogyasztas, int megtet_kilometer)
        {
            this.marka = marka;
            this.tipus = tipus;
            this.gyartasi_ev = gyartasi_ev;
            this.uzemanyag_fogyasztas = uzemanyag_fogyasztas;
            this.megtet_kilometer = megtet_kilometer;
        }

        public string marka { get; set; }
        public string tipus { get; set; }
        public int gyartasi_ev { get; set; }
        public int uzemanyag_fogyasztas { get; set; }
        public int megtet_kilometer { get; set; }

        public int eletkor()
        {
            return DateTime.Now.Year - gyartasi_ev;
        }
        public  double uzemanyag_felhasznalas()
        {
            double osszesUzemanyag = (megtet_kilometer / 100.0 * uzemanyag_fogyasztas);
            return osszesUzemanyag;
        }

        public double atlagfogyasztas_kmre()
        {
            double literPerKilometer = uzemanyag_fogyasztas / 100.0;
                return literPerKilometer;
        }

        public string adatkiiras()
        {
            Console.WriteLine($"Autó adatai:");
            Console.WriteLine($"Márka: {Auto1} ");
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
