using APBD_ZADANIA_Z2.Commands;

var exec = new CommandExecutor();
Dictionary<int, ICommand> cmds = new()
{
    [1] = new CreateUser(),
    [2] = new RegisterDevice(),
    [3] = new ShowAvailableDevices(),
    [4] = new ShowRentReadyDevices(),
    [5] = new RentDevice(),
    [6] = new ReturnDevice(),
    [7] = new MakeDeviceUnavailable(),
    [8] = new ShowActiveRentals(),
    [9] = new ShowExpiredRentals(),
    [0] = new GenerateSummary()
};
while (true)
{
    Console.WriteLine("Wybierz polecenie");

    Console.WriteLine("[1] Dodaj użytkownika do systemu");
    Console.WriteLine("[2] Zarejestruj nowe urządzenie");
    Console.WriteLine("[3] Wyświetl dostepny sprzet");
    Console.WriteLine("[4] Wyświetl sprzęt dostepny do wyporzyczenia");
    Console.WriteLine("[5] Wypozycz sprzet uzytkownikowi");
    Console.WriteLine("[6] Zwrocenie sprzetu");
    Console.WriteLine("[7] Oznacz sprzet jako niedostepny");
    Console.WriteLine("[8] Wyświetl aktywne wyporzyczenia uzytkownika");
    Console.WriteLine("[9] Wyswietl liste przeterminowanych wypozyczen");
    Console.WriteLine("[0] Wygeneruj raport wypozyczalni");
    Console.WriteLine("[x] Wyłącz program");

    var input = Console.ReadLine();

    if (input == "x") Environment.Exit(0);

    if (int.TryParse(input, out var result))
    {
        if (cmds.TryGetValue(result, out var cmd))
            exec.Start(cmd);
        else
            Console.WriteLine("Komenda nie istnieje!");
    }
}