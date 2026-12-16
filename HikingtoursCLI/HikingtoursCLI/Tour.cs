using System;
using System.Collections.Generic;
using System.Text;

namespace HikingtoursCLI
{
    internal class Tour
    {
        public string Nev { get; set; }
        public string Hegyseg { get; set; }
        public DateTime Datum { get; set; }
        public float Tav_km { get; set; }
        public int Szint_m { get; set; }
        public int Letszam { get; set; }
        public string Vezeto { get; set; }

        public override string ToString() =>
            $"\tNev: {Nev}\n" +
            $"\tHegyseg: {Hegyseg}\n" +
            $"\tDatum: {Datum}\n" +
            $"\tTav_km: {Tav_km}" +
            $"\tSzint_m: {Szint_m}" +
            $"\tletszam: {Letszam}" +
            $"\tVezeto: {Vezeto}";
        
            
        
    }
}
