# Projekt Obiektowy w C#

## Opis Projektu
Projekt jest realizacją zadania na przedmiot APBD.
Jest to prosta aplikacja konsolowa symulująca wyporzyczalnie sprzętu

## Decyzje Projektowe

W projekcie możemy wyznaczyć dwie warstwy: 
* warstwa komend - którą realizuję przy pomocy wzorca projektowego Command
każdej komendzie w CLI służy osobna klasa imlementująca interfejs command. Obsługuje ona wejście i wyjście konsoli. Waliduje input użytkownika i zwraca wyniki 
* warstwa rejestrów - realizuje ją przy pomocy wzorca projektowego Singleton. Służy ona przechowywaniu danych. Każdy rejestr odpowiada za swoje dane - użytkownicy, wypożyczenia, sprzęt. Ta warstwa odpowiada za zapis, odczyt danych do listy 

## Dobre praktyki
Projekt realizuje dobre praktyki takie jak SOLID, kod powtarza się głównie w miejscach walidacji inputu od użytkownika
głównie ze względu na to że wraz z potencjalnym rozwojem projektu walidacja np. ID urządzenia może się różnić od walidacji ID wypożyczenia, albo w przypadku jednego i drugiego mogłyby być inne komunikaty więc osobiście nie uważam żeby łamało to zasadę DRY.
Odnośnie zasad solid wygląda to następująco:

* S - Single Responsibility : Zasada ta głównie objawia się głównie w komendach. Realizują one jedno zadanie a operacje na danych delegują do rejestrów(które też tą zasadę spełniają)
* O - Open/Closed Principle : Komendy są stworzone w taki sposób żeby nie było potrzeby zmieniac istniejącego kodu. Jeśli w jakims poleceniu będziemy potrzebowali dodatkowej danej od użytkownika wystarczy ze dodamy kod na pobranie tego.
* L - Liskov Substituion Principle : W każdym przypadku dziedziczenia w aplikacji dzieci implementują i korzystają ze wszystkich funkcjonalności rodziców.
* I - Interface Segregation Principle : Interfejs jest jeden, ale spełnia tą zasadę bo nie jest duży i o wszystkim, tylko ma jedno zadanie - reprezentuje komendę
* D - Dependency Injection : Rejestry są tworzone raz i wstrzykiwane przez konstruktor do komend co spełnia tę zasadę.

Do testowania funkcjonalności najchętniej dodałbym testy, ale nie mam czasu i nie umiem ich robić w C#