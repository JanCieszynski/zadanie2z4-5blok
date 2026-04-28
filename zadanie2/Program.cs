StatusZamowienia mojStatus = StatusZamowienia.Oplacone;
Console.WriteLine($"1. Status zamówienia: {mojStatus}");
PoziomTrudnosci trudnosc = PoziomTrudnosci.Trudny;
Console.WriteLine($"2. Wybrany poziom: {trudnosc}");
DzienTygodnia dzis = DzienTygodnia.Poniedzialek;
if (dzis != DzienTygodnia.Sobota && dzis != DzienTygodnia.Niedziela)
    Console.WriteLine("3. To jest dzień roboczy.");
RolaUzytkownika rola = RolaUzytkownika.Administrator;
Console.WriteLine($"4. Twoja rola to: {rola}");
TrybPracy trybKlimy = TrybPracy.Chlodzenie;
Console.WriteLine($"5. Klimatyzacja ustawiona na: {trybKlimy}");

public enum StatusZamowienia { Nowe, Oplacone, Wyslane, Dostarczone, Anulowane }
public enum PoziomTrudnosci { Latwy, Sredni, Trudny, Ekspert }
public enum DzienTygodnia { Poniedzialek, Wtorek, Sroda, Czwartek, Piatek, Sobota, Niedziela }
public enum RolaUzytkownika { Gosc, Uzytkownik, Moderator, Administrator }
public enum TrybPracy { Chlodzenie, Ogrzewanie, Osuszanie, Wentylacja }