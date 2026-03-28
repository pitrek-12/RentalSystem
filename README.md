# 📦 Uczelniana Wypożyczalnia Sprzętu – Aplikacja Konsolowa

## Opis projektu

Ta aplikacja konsolowa pozwala zarządzać uczelnianą wypożyczalnią sprzętu.  
Umożliwia:

- Dodawanie użytkowników (`Student`, `Employee`)
- Dodawanie sprzętu (`Laptop`, `Projector`, `Camera`)
- Wyświetlanie całego sprzętu lub tylko dostępnego
- Wypożyczanie sprzętu użytkownikom
- Zwroty sprzętu z naliczaniem kar za opóźnienia
- Oznaczanie sprzętu jako niedostępnego
- Wyświetlanie aktywnych i przeterminowanych wypożyczeń
- Generowanie krótkiego raportu podsumowującego stan wypożyczeni

---

## Instrukcja uruchomienia

1. Skopiuj projekt do lokalnego katalogu.
2. Otwórz projekt w Visual Studio lub innym IDE obsługującym C# (.NET 6 lub nowszy).
3. Upewnij się, że wszystkie pliki znajdują się w odpowiednich folderach:
    - `Models` → modele domenowe (`Equipment`, `Rental`, `Users`)
    - `Services` → logika biznesowa (`EquipmentService`, `UserService`, `RentalService`)
    - `Program.cs` → interfejs konsolowy i menu
4. Zbuduj projekt (`Build Solution`).
5. Uruchom projekt (`Start Debugging` lub `Ctrl+F5` w Visual Studio).
6. W konsoli pojawi się menu główne. Wybierz opcje wpisując numer działania i postępuj zgodnie z instrukcjami.

---

## Krótki opis decyzji projektowych

**Dziedziczenie:**  
- Equipment jest klasą abstrakcyjną, z której dziedziczą Laptop, Projector, Camera → dziedziczą wspólne pola (Id, Name, Status) i dodają własne specyficzne cechy.  
- Users to klasa bazowa dla Student i Employee, różniących się maksymalną liczbą aktywnych wypożyczeń.

**Kompozycja i serwisy:**  
- EquipmentService i UserService przechowują listy sprzętu i użytkowników oraz udostępniają metody do ich zarządzania.  
- RentalService zarządza wypożyczeniami i korzysta z powyższych serwisów (wstrzykiwanie zależności przez konstruktor).

**Logika biznesowa:**  
- Limity aktywnych wypożyczeń są różne dla studentów i pracowników.  
- Sprzęt z oznaczeniem Unavailable nie może być wypożyczony.  
- Opóźnienia przy zwrocie naliczają karę według stałej DailyPenalty.

**Interfejs konsolowy:**  
- Całe menu i logika interakcji z użytkownikiem znajduje się w Program.cs.  
- Walidacja wejścia użytkownika zapewnia poprawne wprowadzanie danych (np. “tak/nie” dla kamer z funkcją nagrywania wideo).

**Rozdzielenie odpowiedzialności:**  
- Model domenowy (Models) → struktura danych  
- Logika operacji (Services) → realizacja biznesu  
- Interfejs (Program.cs) → komunikacja z użytkownikiem.

---

## Technologie

- C# (.NET 6 lub nowszy)
- Konsolowa aplikacja (CLI)
- Listy w pamięci jako magazyny danych (bez bazy danych)