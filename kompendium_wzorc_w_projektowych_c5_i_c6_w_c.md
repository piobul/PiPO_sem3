# Kompendium Wzorców Projektowych (Laboratoria C5 i C6 — C#)

Niniejsze opracowanie dzieli każdy wzorzec na dwie części:
1. **Model ogólny (architektura):** abstrakcyjne nazewnictwo ról (`Creator`, `Product`, `Context`, `State`, `Strategy`), relacje między klasami oraz wymagane słowa kluczowe języka C#.
2. **Konkretny przykład:** odniesienie do kodu realizowanego na laboratoriach.

---

## Słowniczek kluczowych mechanizmów C# (wspólny dla wszystkich wzorców)

Zanim przejdziesz do wzorców, musisz bezbłędnie rozumieć pięć mechanizmów języka C#, na których opierają się wszystkie poniższe schematy:

* **`abstract class` (klasa abstrakcyjna):** Szablon dla klas pochodnych. Uniemożliwia utworzenie instancji bezpośrednio operatorem `new` (np. `new AbstractProduct()`). Służy do definiowania wspólnych pól oraz wymuszania kontraktu na podklasach.
* **`abstract` przed metodą:** Deklaracja metody bez implementacji (bez nawiasów klamrowych `{}`, zakończona średnikiem `;`). Wymusza na każdej nieabstrakcyjnej klasie dziedziczącej dostarczenie własnej wersji tej metody przy użyciu słowa `override`.
* **`virtual` oraz `override`:** Słowo `virtual` w klasie bazowej oznacza metodę, która posiada domyślną implementację, ale podklasy **mogą** ją nadpisać (`override`). Dzięki późnemu wiązaniu (polimorfizmowi) w czasie działania programu wywoływana jest wersja metody zgodna z rzeczywistym typem obiektu w pamięci, a nie typem zmiennej.
* **`protected`:** Modyfikator dostępu ukrywający pole lub metodę przed światem zewnętrznym (tak jak `private`), ale udostępniający je wszystkim klasom dziedziczącym.
* **Kompozycja (zawieranie) vs Dziedziczenie:** Dziedziczenie (`class B : A`) oznacza relację *„jest czymś”* (np. `ConcreteState` jest `State`). Kompozycja oznacza posiadanie referencji do innego obiektu jako pola klasy (np. `Context` przechowuje pole typu `State`). Wzorce behawioralne (Stan, Strategia) opierają się na połączeniu obu tych mechanizmów.

---

# CZĘŚĆ I: Wzorce kreacyjne (Laboratorium C5)

Wzorce kreacyjne rozwiązują problem **sztywnego powiązania kodu z operatorem `new`**. Oddzielają moment i sposób tworzenia obiektu od jego późniejszego używania.

---

## 1. Metoda Fabrykująca (Factory Method)

### A. Model ogólny i nazewnictwo
Wzorzec definiuje interfejs (klasę bazową) do tworzenia **pojedynczego obiektu**, ale pozwala podklasom zdecydować, jakiej dokładnie klasy instancja zostanie utworzona.

#### Uczestnicy wzorca:
1. **`Product` (Produkt abstrakcyjny):** Klasa bazowa (`abstract class`) dla wszystkich obiektów, które mogą zostać wyprodukowane.
2. **`ConcreteProductA`, `ConcreteProductB` (Konkretne produkty):** Klasy dziedziczące po `Product`, reprezentujące konkretne warianty obiektów.
3. **`Creator` (Kreator / Fabryka abstrakcyjna):** Klasa abstrakcyjna deklarująca metodę fabrykującą:
   ```csharp
   abstract class Creator
   {
       public abstract Product FactoryMethod();
   }
   ```
4. **`ConcreteCreatorA`, `ConcreteCreatorB` (Konkretne fabryki):** Klasy dziedziczące po `Creator`, które nadpisują (`override`) `FactoryMethod()` i wewnątrz niej wywołują operator `new` dla konkretnego produktu (`return new ConcreteProductA();`).
5. **`Client` (Klient / Serwis):** Klasa korzystająca z fabryki. Otrzymuje obiekt typu `Creator` (np. przez wstrzyknięcie w konstruktorze) i wywołuje `creator.FactoryMethod()`, odbierając wynik jako ogólny `Product`.

#### Kluczowe wnioski architektoniczne:
* **Polimorfizm kreacji:** Klient może przechowywać kolekcję różnych fabryk jako `List<Creator>` i w pętli wywoływać `FactoryMethod()` bez instrukcji warunkowych `if`/`switch`.
* **Zasada Otwarte-Zamknięte (OCP):** Zmiana sposobu tworzenia obiektu (np. dodanie losowania parametrów wewnątrz `ConcreteCreatorA`) lub podstawienie nowej podklasy fabryki nie wymaga modyfikacji ani jednej linijki kodu w klasie `Client`.
* **Konstruktor vs Metoda fabrykująca:** Zwykły konstruktor `new ConcreteProduct()` zawsze alokuje nowy obiekt dokładnie tej jednej klasy. Metoda fabrykująca może zwrócić dowolny podtyp klasy `Product`, pobrać gotowy obiekt z puli (cache), ukryć złożoną inicjalizację lub zwrócić `null`.

### B. Konkretny przykład (z laboratorium C5)
* `Product` $\rightarrow$ `Vehicle` (oraz `Train`, `Bus`, `Car` jako `ConcreteProduct`).
* `Creator` $\rightarrow$ `VehicleFactory` z metodą `public abstract Vehicle Create();`.
* `ConcreteCreator` $\rightarrow$ `TrainFactory`, `BusFactory`, `CarFactory` (który wewnątrz `Create()` losuje markę, silnik i rocznik samochodu).
* `Client` $\rightarrow$ `CarRentalService`, który przyjmuje `CarFactory` w konstruktorze i w metodzie `Rent()` wywołuje wyłącznie `carFactory.Create()`.

---

## 2. Fabryka Abstrakcyjna (Abstract Factory)

### A. Model ogólny i nazewnictwo
Wzorzec dostarcza interfejs (klasę bazową) do tworzenia **całych rodzin powiązanych lub zależnych od siebie obiektów** bez określania ich konkretnych klas.

#### Uczestnicy wzorca:
1. **`AbstractProductA` oraz `AbstractProductB` (Abstrakcyjne produkty rodziny):** Niezależne hierarchie klas abstrakcyjnych reprezentujące różne typy obiektów, które muszą ze sobą współgrać (np. produkt główny i dodatek).
2. **`ConcreteProductA1`, `ConcreteProductA2` oraz `ConcreteProductB1`, `ConcreteProductB2`:** Konkretne warianty produktów należące do poszczególnych rodzin (np. rodzina wariantu 1 oraz rodzina wariantu 2).
3. **`AbstractFactory` (Fabryka abstrakcyjna):** Klasa bazowa deklarująca **zestaw metod fabrykujących** — po jednej dla każdego typu produktu w rodzinie:
   ```csharp
   abstract class AbstractFactory
   {
       public abstract AbstractProductA CreateProductA();
       public abstract AbstractProductB CreateProductB();
   }
   ```
4. **`ConcreteFactory1`, `ConcreteFactory2` (Konkretne fabryki rodzin):** Klasy dziedziczące po `AbstractFactory`. Każda z nich odpowiada za produkcję spójnego zestawu produktów (np. `ConcreteFactory1` tworzy wyłącznie parę `ConcreteProductA1` + `ConcreteProductB1`). Jeśli dany wariant nie posiada drugiego produktu, metoda może zwrócić `null`.

#### Różnica względem Metody Fabrykującej:
* **Metoda Fabrykująca** tworzy **jeden** produkt i opiera się na nadpisaniu pojedynczej metody w podklasach.
* **Fabryka Abstrakcyjna** tworzy **wiele powiązanych produktów** (całą rodzinę) i gwarantuje ich kompatybilność (klient nigdy nie otrzyma produktu A z rodziny 1 połączonego z produktem B z rodziny 2).

### B. Konkretny przykład (z laboratorium C5)
* `AbstractProductA` $\rightarrow$ `Vehicle` (`Metro`, `Bicycle`, `Car`, `Bus`, `Train`).
* `AbstractProductB` $\rightarrow$ `Ticket` (`MetroTicket`, `BusTicket`, `TrainTicket`).
* `AbstractFactory` $\rightarrow$ `TransportFactory` posiadająca chronione pole `protected string travelMode` oraz dwie metody abstrakcyjne: `CreateVehicle()` i `CreateTicket()`.
* `ConcreteFactory` $\rightarrow$ `CityTransportFactory` oraz `IntercityTransportFactory`, które pilnują, aby dla wybranego `travelMode` zwrócić pojazd oraz pasujący do niego bilet (lub `null` dla roweru i samochodu).

---

# CZĘŚĆ II: Wzorce behawioralne / czynnościowe (Laboratorium C6)

Wzorce behawioralne opisują sposoby komunikacji między obiektami oraz podziału odpowiedzialności. Oba omawiane wzorce eliminują rozbudowane instrukcje warunkowe (`if` / `switch`), przenosząc różne warianty zachowań do osobnych klas.

---

## 3. Wzorzec Stan (State)

### A. Model ogólny i nazewnictwo
Wzorzec pozwala obiektowi **zmieniać swoje zachowanie w zależności od jego wewnętrznego stanu**. Z zewnątrz wygląda to tak, jakby obiekt zmienił swoją klasę w trakcie działania programu.

#### Uczestnicy wzorca:
1. **`Context` (Kontekst):** Główny obiekt aplikacji, z którym wchodzi w interakcję użytkownik.
   * Przechowuje prywatne pole z referencją do aktualnego obiektu stanu: `private State currentState;`.
   * Udostępnia publiczną metodę pozwalającą stanom na przełączenie stanu kontekstu: `public void ChangeState(State newState) { currentState = newState; }`.
   * Nie zawiera logiki warunkowej — każde wywołanie akcji użytkownika deleguje bezpośrednio do aktualnego stanu (`public void RequestA() { currentState.HandleA(); }`).
2. **`State` (Stan abstrakcyjny):** Klasa abstrakcyjna definiująca wspólny interfejs dla wszystkich stanów oraz przechowująca referencję zwrotną do kontekstu:
   ```csharp
   abstract class State
   {
       protected Context context;
       public State(Context context) { this.context = context; }

       public abstract void HandleA();
       public abstract void HandleB();
   }
   ```
3. **`ConcreteStateA`, `ConcreteStateB` (Konkretne stany):** Klasy dziedziczące po `State`. Każda implementuje akcje właściwe dla danego trybu pracy oraz — gdy zachodzi taka potrzeba — **sama przełącza kontekst w nowy stan**, wywołując `context.ChangeState(new ConcreteStateB(context));`.

#### Kluczowe wnioski architektoniczne:
* Przekazanie `this` w konstruktorze stanu (`new ConcreteStateA(this)`) jest niezbędne, aby obiekt stanu posiadał uchwyt do `Context` i mógł wywołać `ChangeState(...)`.
* Pole `context` w klasie `State` musi mieć modyfikator `protected`, aby klasy pochodne (`ConcreteStateA`, `ConcreteStateB`) miały do niego dostęp.

### B. Konkretny przykład (z laboratorium C6)
* `Context` $\rightarrow$ `GameApp` przechowujący pole `private GameState currentState` oraz metody `EnterButton()`, `EscapeButton()`, `TabButton()`, `KeyboardInput(string s)`.
* `State` $\rightarrow$ `GameState` z chronionym polem `protected GameApp parentApp`.
* `ConcreteState` $\rightarrow$ `MenuState`, `PlayingState`, `ChatState`, `ShopState`. Przykładowo w `MenuState` wywołanie `EnterButton()` uruchamia rozgrywkę i wywołuje `parentApp.ChangeState(new PlayingState(parentApp))`, natomiast w `PlayingState` ten sam przycisk otwiera czat (`ChatState`).

---

## 4. Wzorzec Strategia (Strategy)

### A. Model ogólny i nazewnictwo
Wzorzec definiuje **rodzinę wymiennych algorytmów**, zamyka każdy z nich w osobnej klasie i pozwala na ich swobodne podmienianie w trakcie działania programu, niezależnie od klienta, który z nich korzysta.

#### Uczestnicy wzorca:
1. **`Context` (Kontekst):** Klasa wykonująca główne zadanie biznesowe za pomocą wybranego algorytmu.
   * Przechowuje prywatne pole typu abstrakcyjnej strategii: `private Strategy strategy;`.
   * Udostępnia metodę ustawiającą lub podmieniającą strategię z zewnątrz: `public void SetStrategy(Strategy newStrategy) { strategy = newStrategy; }`.
   * Wywołuje algorytm poprzez delegację: `public Result ExecuteTask(Data data) { return strategy.Algorithm(data); }`.
2. **`Strategy` (Strategia abstrakcyjna):** Klasa abstrakcyjna (lub interfejs) deklarująca sygnaturę algorytmu wspólną dla wszystkich wariantów:
   ```csharp
   abstract class Strategy
   {
       public abstract Result Algorithm(Data data);
   }
   ```
3. **`ConcreteStrategyA`, `ConcreteStrategyB` (Konkretne strategie):** Klasy dziedziczące po `Strategy`, implementujące ten sam problem za pomocą różnych algorytmów. Konkretne strategie **nie posiadają** referencji do klasy `Context`.

### B. Konkretny przykład (z laboratorium C6)
* `Context` $\rightarrow$ `Sorter` z polem `private SortingAlgorithm algorithm`, metodą `SetAlgorithm(...)` oraz metodą `Sort(List<int> list)`.
* `Strategy` $\rightarrow$ `SortingAlgorithm` z metodą `public abstract List<int> Sort(List<int> list);`.
* `ConcreteStrategy` $\rightarrow$ `InsertionSort` (sortowanie przez wstawianie) oraz `SelectionSort` (sortowanie przez wybieranie). W `Main` obiekt `mySorter` najpierw sortuje listę przy użyciu `InsertionSort`, a następnie w trakcie działania programu strategia zostaje podmieniona przez `mySorter.SetAlgorithm(new SelectionSort())`.

---

# CZĘŚĆ III: Zestawienie porównawcze (Stan vs Strategia)

Diagramy klas UML dla wzorców **Stan** oraz **Strategia** są niemal identyczne (obie opierają się na klasie `Context` przechowującej referencję do klasy bazowej z podklasami), jednak różnią się intencją i przepływem sterowania:

| Kryterium porównawcze | Wzorzec Stan (`State`) | Wzorzec Strategia (`Strategy`) |
| :--- | :--- | :--- |
| **Główny cel** | Zmiana **zachowania** obiektu zależnie od jego aktualnego stanu (różne akcje dla tych samych wywołań). | Wykonanie **tego samego zadania** na różne sposoby (wymienne algorytmy). |
| **Kto decyduje o zmianie?** | **Sam obiekt stanu** (lub kontekst) automatycznie przełącza się w kolejny stan w wyniku akcji. | **Kod zewnętrzny (klient)** ręcznie wstrzykuje lub podmienia strategię metodą `SetStrategy()`. |
| **Świadomość istnienia kontekstu** | Podklasy `ConcreteState` **znają `Context`** (przez pole `protected`), aby wywołać `ChangeState()`. | Podklasy `ConcreteStrategy` **nie wiedzą o istnieniu `Context`** — są całkowicie niezależne. |
| **Powiązania między podklasami** | Stany znają swoich następników (np. `MenuState` tworzy `PlayingState`). | Strategie nic o sobie nie wiedzą (np. `InsertionSort` nie wie o `SelectionSort`). |