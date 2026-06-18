# HIERARCHIA KLAS - POJAZDY
# Aleksandra Mazur 16547

## Opis działania aplikacji
1. Baza i cechy: Program posiada jedną główną klasę-matkę (Pojazd), która daje wszystkim pojazdom wspólne cechy (nazwę, prędkość itp.), oraz trzy "nakładki" (Interfejsy), które określają, co dany pojazd potrafi zrobić (jeździć, latać lub pływać)
2. Miksowanie możliwości: Kiedy tworzymy konkretny pojazd (np. Amfibię), mówimy programowi, że dziedziczy on cechy po Pojazd, ale dodajemy mu jednocześnie dwie nakładki: IJezdzi oraz IPlywa
3. Automatyczne wyświetlanie: W pliku Program.cs wszystkie te różne maszyny wrzucamy do jednego wspólnego worka (listy). Pętla przechodzi po każdym z nich i automatycznie sprawdza, jakie nakładki posiada dany obiekt, po czym wypisuje jego pełne możliwości w konsoli
