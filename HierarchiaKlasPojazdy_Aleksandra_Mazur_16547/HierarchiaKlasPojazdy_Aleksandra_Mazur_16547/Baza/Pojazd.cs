using System;
using System.Collections.Generic;
using System.Text;
using HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Interfejsy;
namespace HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Baza
{
    public abstract class Pojazd
    {
        public string Nazwa { get; }
        public string Producent { get; }
        public int MaksymalnaPredkosc { get; }
        public int LiczbaPasazerow { get; }
        public abstract string TypNapedu { get; }

        protected Pojazd(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
        {
            Nazwa = nazwa;
            Producent = producent;
            MaksymalnaPredkosc = maksymalnaPredkosc;
            LiczbaPasazerow = liczbaPasazerow;
        }
        protected virtual List<string> PobierzMozliwosci()
        {
            var mozliwosci = new List<string>();
            if (this is IJezdzi) mozliwosci.Add("- jeździ");
            if (this is ILata) mozliwosci.Add("- lata");
            if (this is IPlywa) mozliwosci.Add("- pływa");
            return mozliwosci;
        }
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Nazwa: {Nazwa}");
            sb.AppendLine($"Producent: {Producent}");
            sb.AppendLine($"Maksymalna prędkość: {MaksymalnaPredkosc} km/h");
            sb.AppendLine($"Liczba pasażerów: {LiczbaPasazerow}");
            sb.AppendLine($"Typ napędu: {TypNapedu}");
            sb.AppendLine("Możliwości:");

            foreach (var mozliwosc in PobierzMozliwosci())
            {
                sb.AppendLine(mozliwosc);
            }
            return sb.ToString();
        }
    }
}