# Architektura Techniczna i Plan Realizacji: Arctic Nuclear Icebreaker

## 1. Założenia Techniczne i Wymogi Zaliczeniowe (AGH – PO)
* **Język i środowisko:** C# (.NET 8/9).
* **Zasady SOLID (priorytet zaliczeniowy):**
  * **SRP & DIP:** Bezwzględny podział na bibliotekę logiki symulacji (`Icebreaker.Core`) oraz warstwę prezentacji (`Icebreaker.UI2D`). Silnik nie posiada żadnych referencji do bibliotek graficznych.
  * **OCP & LSP:** Rozszerzalność poprzez interfejsy (nowe typy lodu, awarii, kontraktów czy podzespołów reaktora dodawane bez modyfikacji głównej pętli symulacji).
  * **ISP:** Małe, wyspecjalizowane interfejsy (`IReactorComponent`, `IIceTerrain`, `IEmergencyEvent`, `IContractType`, `IShipController`).
* **Skala projektu:** Powyżej 25–30 wyspecjalizowanych klas dziedzinowych (z łatwością przekraczające próg 20 klas bez sztucznego rozbudowywania warstwy tekstowej).
* **Dane konfiguracyjne i zapis gry:** Przechowywane w plikach JSON (`System.Text.Json`) – parametry kontraktów, definicje frakcji, statystyki lodołamaczy, scenariusze pogodowe oraz stan zapisanej firmy.

## 2. Struktura Solucji w C#
1. `Icebreaker.Core` *(Class Library – silnik gry)*:
   * `Reactor/` – model termodynamiczny i fizyczny reaktora (rdzeń, kasety paliwowe, pręty kontrolne, obieg pierwotny, wytwornica pary, turbina, skraplacz, pompy, układ grzałek przeciwzamrożeniowych, czujniki).
   * `Navigation/` – graf/siatka szlaków arktycznych, klasy pokrywy lodowej, system *Fog of War* (błąd pomiarowy grubości lodu), pogoda.
   * `Ship/` – kadłub, napęd śrubowy, systemy pokładowe, ekipy naprawcze, moduły radaru/sonaru.
   * `Economy/` – kontrakty (udrażnianie tras, eskorta konwojów, zasilanie stacji polarnych), frakcje i system reputacji, zarządzanie firmą (`Company`), kapitanowie AI (`AIShipController`).
   * `Events/` – generator i obsługa sytuacji kryzysowych (awarie pomp, wycieki, zamarzanie zaworów, zatrucie ksenonowe).
2. `Icebreaker.UI2D` *(Aplikacja 2D – rekomendowane: Raylib-cs)*:
   * Warstwa wizualizacji komunikująca się z `Icebreaker.Core` poprzez fasadę/kontroler gry (`GameSimulationEngine`).
3. `Icebreaker.ConsoleTest` *(Opcjonalny projekt startowy)*:
   * Lekki interfejs tekstowy do szybkiej weryfikacji równań cieplnych i bilansu mocy reaktora przed uruchomieniem warstwy 2D.

## 3. Kluczowe Elementy Obiektowe (OOP)

### Interfejsy i Polimorfizm
* `IReactorComponent` – metoda `UpdateTick(ReactorContext context): ComponentStatus` (przelicza stan każdego elementu elektrowni w danej turze).
* `IIceTerrain` – metody `CalculateRequiredPower(double targetSpeed): double` oraz `CalculateHullWear(double hullArmor): double` (polimorficzne zachowanie lodu młodego, wieloletniego i torosów).
* `IEmergencyEvent` – metody `ApplyEffect(IcebreakerShip ship): void` oraz `TryResolve(RepairTeam team): bool` (obsługa awarii technicznych i zamarzania instalacji).
* `IContractType` – metody `EvaluateProgress(IcebreakerShip ship, RouteSegment segment): ContractStatus` oraz `CalculatePayout(): decimal` (obsługa zleceń transportowych, eskortowych i energetycznych).
* `IShipController` – wspólny kontrakt dla statku sterowanego ręcznie przez gracza (`PlayerShipController`) oraz symulowanego w tle (`AIShipController`).

### Kompozycja i Agregacja
* **Kompozycja:** `NuclearReactor` składa się z `ReactorCore` (zawierającego kolekcję `FuelAssembly`), `ControlRodSystem`, `PrimaryCoolingLoop`, `SecondaryCoolingLoop` oraz `AntiFreezeHeaterSystem`.
* **Agregacja:** `Company` (korporacja gracza) agreguje listę posiadanych lodołamaczy (`List<IcebreakerShip>`), zatrudnionych kapitanów (`List<HiredCaptain>`), wykupione satelity zwiadowcze (`List<ReconSatellite>`) oraz aktywne kontrakty (`List<Contract>`).

### Wzorce Projektowe
* **State (Stan) – główny wzorzec:** `IReactorState` (`ColdShutdownState`, `NormalOperationState`, `OverheatingAlertState`, `FrozenLoopState`, `ScramEmergencyState`). Zmienia fizykę reakcji oraz zestaw dostępnych akcji operatora.
* **Observer (Obserwator):** Czujniki (`Sensor`) powiadamiają centralny system alarmów (`AlarmSystem`) o przekroczeniu progów krytycznych lub usterkach odczytu.
* **Strategy (Strategia):** Wymienne profile zachowania kapitanów AI we flocie (`CautiousCaptainStrategy`, `AggressiveCaptainStrategy`, `EcoCaptainStrategy`).

## 4. Podział na Etapy Realizacji (Roadmap)

### Etap 1 i 2: Dokumentacja i UML (Wymogi uczelniane)
* [ ] Złożenie planu projektu i konsultacja wzorca projektowego z prowadzącym.
* [ ] Przygotowanie diagramu klas UML obejmującego `Icebreaker.Core` oraz wzorzec *State*.

### Etap 3: Część Podstawowa – Silnik + Grywalne 2D (Priorytet Główny)
* [ ] Implementacja fizyki reaktora (ciepło, ciśnienie, ksenon, zamarzanie rurociągów) w `Icebreaker.Core`.
* [ ] Implementacja mapy szlaków z dynamicznym *Fog of War* (błąd pomiarowy malejący po przebyciu trasy), pogody, awarii oraz 3 typów kontraktów (trasa, konwój, zasilanie stacji) wczytywanych z JSON.
* [ ] Implementacja systemu 3 frakcji z wzajemnym wpływem reputacji.
* [ ] Stworzenie interfejsu `Icebreaker.UI2D` (Mapa Arktyki, Pulpit Reaktora, Ekran Portu).

### Etap 4: Część Dodatkowa – Rozwój Korporacji i Floty (Po osiągnięciu grywalnego MVP)
* [ ] Dodanie zakupu kolejnych klas lodołamaczy, rekrutacji kapitanów AI (`AIShipController`) oraz zakupu własnych satelitów redukujących błąd pomiarowy lodu na całej mapie.
* [ ] Rozbudowa mapy 2D o śledzenie w czasie rzeczywistym statków całej floty gracza i przełączanie się między trybem kapitana a trybem menedżera korporacji.