using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ludzie3pwt
{
    public class Osoba : ICloneable
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public DateOnly DataUr {  get; set; }
        public double Wzrost { get; set; }
        public bool Student {  get; set; }

        public Osoba() { }
        public Osoba(string imie, string nazwisko, DateOnly dataUr, double wzrost, bool student)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            DataUr = dataUr;
            Wzrost = wzrost;
            Student = student;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
