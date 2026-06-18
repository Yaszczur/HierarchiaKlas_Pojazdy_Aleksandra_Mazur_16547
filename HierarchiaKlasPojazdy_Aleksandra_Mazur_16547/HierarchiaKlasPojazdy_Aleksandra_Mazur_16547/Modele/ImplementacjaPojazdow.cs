using System;
using HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Baza;
using HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Interfejsy;

namespace HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Modele
{
    // 1. Samochód
    public class Samochod : Pojazd, IJezdzi
    {
        public override string TypNapedu => "Spalinowy / Elektryczny";
        public Samochod(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
            : base(nazwa, producent, maksymalnaPredkosc, liczbaPasazerow) { }
        public void Jedz() => Console.WriteLine($"{Nazwa} jedzie po drodze.");
    }

    // 2. Wodnosamolot
    public class Wodnosamolot : Pojazd, ILata, IPlywa
    {
        public override string TypNapedu => "Śmigłowy";
        public Wodnosamolot(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
            : base(nazwa, producent, maksymalnaPredkosc, liczbaPasazerow) { }
        public void Lec() => Console.WriteLine($"{Nazwa} wznosi się w powietrze.");
        public void Plyn() => Console.WriteLine($"{Nazwa} płynie po wodzie.");
    }

    // 3. Rower (Nowość!)
    public class Rower : Pojazd, IJezdzi
    {
        public override string TypNapedu => "Siła ludzkich mięśni";
        public Rower(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
            : base(nazwa, producent, maksymalnaPredkosc, liczbaPasazerow) { }
        public void Jedz() => Console.WriteLine($"{Nazwa} przemieszcza się ścieżką rowerową.");
    }

    // 4. Helikopter (Nowość!)
    public class Helikopter : Pojazd, ILata
    {
        public override string TypNapedu => "Turbowałowy (Wirnik)";
        public Helikopter(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
            : base(nazwa, producent, maksymalnaPredkosc, liczbaPasazerow) { }
        public void Lec() => Console.WriteLine($"{Nazwa} startuje pionowo w górę.");
    }

    // 5. Amfibia (Nowość!)
    public class Amfibia : Pojazd, IJezdzi, IPlywa
    {
        public override string TypNapedu => "Spalinowy (Koła i Śruba wodna)";
        public Amfibia(string nazwa, string producent, int maksymalnaPredkosc, int liczbaPasazerow)
            : base(nazwa, producent, maksymalnaPredkosc, liczbaPasazerow) { }
        public void Jedz() => Console.WriteLine($"{Nazwa} zjeżdża z plaży na asfalt.");
        public void Plyn() => Console.WriteLine($"{Nazwa} płynie przez rzekę.");
    }
}