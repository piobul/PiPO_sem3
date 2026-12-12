# Kompendium Wzorców Projektowych (Laboratoria C7 i C8 — C#)

Niniejsze opracowanie kontynuuje konwencję z poprzednich zajęć i dzieli każdy wzorzec na dwie części:

1. **Model ogólny (architektura):** abstrakcyjne nazewnictwo ról (`Command`, `Receiver`, `Invoker`, `Target`, `Adapter`, `Adaptee`, `Component`, `Leaf`, `Composite`, `Decorator`), relacje między klasami oraz wymagane mechanizmy języka C#.
2. **Konkretny przykład:** odniesienie do kodu realizowanego na laboratoriach C7 i C8.

---

## Słowniczek nowych mechanizmów C# (kluczowych dla C7 i C8)

* **`interface` (interfejs):** Czysty kontrakt określający, jakie metody i właściwości klasa **musi** udostępniać. Nie zawiera pól (zmiennych) ani konstruktorów. Wszystkie składowe w interfejsie są domyślnie `public` i `abstract`, więc nie używa się tych słów w jego deklaracji.
* **Implementacja interfejsu a słowo `override`:** Gdy klasa implementuje interfejs (`class ConcreteCommand : ICommand`), jej metody zapisujemy normalnie jako `public void Execute()` — **bez słowa kluczowego `override`**. Słowo `override` stosujemy wyłącznie podczas nadpisywania metod `abstract` lub `virtual` z klasy bazowej.
* **Wielodziedziczenie interfejsów vs klas:** W języku C# klasa może dziedziczyć tylko po **jednej** klasie bazowej, ale może implementować **dowolną liczbę** interfejsów (np. `class MyAdapter : BaseClass, IFirstInterface, ISecondInterface`).
* **Delegacja (przekierowanie wywołania):** Mechanizm polegający na tym, że obiekt zewnętrzny (np. `Adapter`, `Decorator`, `Composite`) nie wykonuje całej pracy samodzielnie, lecz przekazuje wywołanie metody lub właściwości (`get`/`set`) do obiektu przechowywanego w swoim wnętrzu.

---

# CZĘŚĆ I: Wzorce z Laboratorium C7 (Polecenie i Adapter)

## 1. Wzorzec Polecenie (Command)

### A. Model ogólny i nazewnictwo

Wzorzec **Polecenie** (behawioralny) zamienia żądanie wykonania określonej czynności w **samodzielny obiekt**. Obiekt ten zawiera wszystkie informacje potrzebne do wykonania akcji (odbiorcę, metodę oraz parametry), co pozwala oddzielić moment zlecenia zadania od momentu jego realizacji.

#### Uczestnicy wzorca:

1. **`Receiver` (Odbiorca):** Zwykła klasa wykonująca właściwą logikę biznesową. Nie wie o istnieniu interfejsu poleceń ani obiektu wywołującego.
2. **`ICommand` (Interfejs polecenia):** Deklaruje pojedynczą, wspólną metodę uruchamiającą akcję:
   ```csharp
   interface ICommand
   {
       void Execute();
   }
   ```
3. **`ConcreteCommand` (Konkretne polecenie):** Klasa implementująca `ICommand`. Przechowuje w prywatnych polach referencję do konkretnego odbiorcy (`Receiver`) oraz zestaw parametrów przekazanych przez konstruktor. W metodzie `Execute()` wywołuje odpowiednią metodę odbiorcy z zapamiętanymi argumentami.
4. **`Invoker` (Wywołujący / Harmonogram):** Klasa przechowująca obiekt polecenia lub całą ich kolekcję (np. `List<ICommand>`, `Dictionary<int, ICommand>`). Uruchamia polecenia poprzez wywołanie `command.Execute()`, nie znając ich wewnętrznych szczegółów ani typów odbiorców.
5. **`Client` (Klient):** Tworzy instancje odbiorców, pakuje je wraz z parametrami w obiekty konkretnych poleceń i przekazuje do obiektu `Invoker`.

#### Kluczowe wnioski architektoniczne:

* **Hermetyzacja parametrów:** Klasa `Invoker` nie musi przechowywać haseł, konfiguracji ani znać sygnatur metod różnych odbiorców — wszystko jest zamknięte wewnątrz obiektu `ConcreteCommand`.
* **Kolejkowanie, historia i cofanie operacji:** Ponieważ polecenia są zwykłymi obiektami implementującymi wspólny interfejs, można je zapisywać na liście, wykonywać z opóźnieniem (harmonogram), zmieniać ich kolejność lub realizować mechanizm `Undo()`.

### B. Konkretny przykład (z laboratorium C7)

* **Zadanie 1 (Inteligentny dom):**
  * `Receiver` $\rightarrow$ `WiFi`, `Thermostat`, `SecurityAlarm`.
  * `ICommand` $\rightarrow$ `ISmartHomeExecutable` z metodą `void Execute();`.
  * `ConcreteCommand` $\rightarrow$ `StartWiFiCommand` (przechowuje `WiFi` oraz `password`), `SetThermostatCommand` (`Thermostat` oraz `temperature`), `SetAlarmCommand` (`SecurityAlarm` oraz `password`).
  * `Invoker` $\rightarrow$ `SmartHomeScheduler`, który trzyma `Dictionary<int, ISmartHomeExecutable>` i w metodzie `Run()` uruchamia zaplanowane akcje o wyznaczonych godzinach.
* **Zadanie domowe (Wycieczka turystyczna):**
  * `Receiver` $\rightarrow$ `Museum`, `Restaurant`, `BoatCruise`, `StadiumTour`.
  * `ICommand` $\rightarrow$ `IVisitTouristAttraction` z metodą `void Visit();`.
  * `ConcreteCommand` $\rightarrow$ `VisitMuseumCommand`, `VisitRestaurantCommand`, `VisitBoatCruiseCommand`, `VisitStadiumTourCommand`.
  * `Invoker` $\rightarrow$ `TripScheduler` przechowujący `List<IVisitTouristAttraction>` i realizujący zwiedzanie w metodzie `Trip()`.

---

## 2. Wzorzec Adapter (Adapter)

### A. Model ogólny i nazewnictwo

Wzorzec **Adapter** (strukturalny) umożliwia współpracę dwóch klas o **niekompatybilnych interfejsach**. Działa jak warstwa pośrednicząca (przejściówka), która tłumaczy wywołania oczekiwane przez klienta na wywołania zrozumiałe dla istniejącej klasy.

#### Uczestnicy wzorca:

1. **`Target` (Cel / Oczekiwany interfejs lub klasa bazowa):** Typ, z którym potrafi współpracować obecny system klienta.
2. **`Adaptee` (Klasa adaptowana):** Istniejąca lub nowa klasa dostarczająca potrzebną funkcjonalność, ale posiadająca inne nazwy metod lub inną listę parametrów niż `Target`.
3. **`Adapter` (Adapter obiektowy):** Klasa, która:
   * **dziedziczy po `Target`** (lub go implementuje), dzięki czemu może być podstawiona w dowolnym miejscu oczekującym typu `Target`,
   * **zawiera prywatne pole typu `Adaptee`** (kompozycja) oraz ewentualne brakujące dane uzupełniające,
   * **nadpisuje (`override`) metody i właściwości z `Target`**, tłumacząc je na wywołania metod obiektu `Adaptee`.

```csharp
class Adapter : Target
{
    private Adaptee adaptee;

    public Adapter(Adaptee adaptee)
    {
        this.adaptee = adaptee;
    }

    public override void Request(string data)
    {
        // Konwersja parametrów i wywołanie metody na obiekcie adaptee
        adaptee.SpecificRequest(extraContext, data);
    }
}
```

#### Kluczowe wnioski architektoniczne:

* **Adapter obiektowy zamiast klasowego:** W języku C# nie istnieje wielodziedziczenie klas, dlatego stosujemy adapter obiektowy (dziedziczenie po `Target` + kompozycja obiektu `Adaptee`).
* **Spójność stanu:** Jeżeli klasa bazowa `Target` posiada wirtualne właściwości sterujące stanem urządzenia (np. włącz/wyłącz), `Adapter` musi również je nadpisać (`override`), aby przekierować odczyt i zapis (`get`/`set`) do wewnętrznego obiektu `Adaptee`.

### B. Konkretny przykład (z laboratorium C7)

* `Target` $\rightarrow$ `WiFi` (klasa oczekująca tylko hasła w metodzie `Login(string pwd)`).
* `Adaptee` $\rightarrow$ `WiFi2` (nowy router wymagający nazwy sieci oraz hasła w metodzie `Login(string network, string pwd)`).
* `Adapter` $\rightarrow$ `WiFiAdapter : WiFi`, który przechowuje `private WiFi2 router` oraz `private string net`, wywołuje konstruktor bazowy `: base(_net, "")` i nadpisuje zarówno `Login(string pwd)`, jak i właściwość `IsCurrentlyOn`.

---

# CZĘŚĆ II: Wzorce z Laboratorium C8 (Kompozyt i Dekorator)

Oba wzorce z laboratorium C8 należą do **wzorców strukturalnych** i opierają się na tym samym fundamencie: **klasa pośrednicząca implementuje ten sam interfejs, co obiekty przechowywane w jej środku**.

## 3. Wzorzec Kompozyt (Composite)

### A. Model ogólny i nazewnictwo

Wzorzec **Kompozyt** pozwala składać obiekty w struktury drzewiaste oraz traktować **pojedyncze obiekty i całe ich grupy w jednolity sposób** za pośrednictwem wspólnego interfejsu.

#### Uczestnicy wzorca:

1. **`IComponent` (Komponent):** Wspólny interfejs dla pojedynczych elementów oraz ich grup. Deklaruje operacje wspólne dla obu (np. `Operation()`).
2. **`Leaf` (Liść):** Klasa reprezentująca pojedynczy, niepodzielny element struktury. Implementuje `IComponent` i wykonuje właściwą operację.
3. **`Composite` (Kompozyt / Kontener):** Klasa również implementująca `IComponent`, przechowująca wewnętrzną **kolekcję elementów** (`List<IComponent>`).
   * Udostępnia metody zarządzania dziećmi: `Add(IComponent c)` oraz `Remove(IComponent c)`.
   * W metodzie `Operation()` iteruje po swojej liście i wywołuje `Operation()` na każdym elemencie (lub agreguje wyniki cząstkowe).

```csharp
class Composite : IComponent
{
    private List<IComponent> children = new List<IComponent>();

    public void Add(IComponent component) => children.Add(component);
    public void Remove(IComponent component) => children.Remove(component);

    public void Operation()
    {
        foreach (IComponent child in children)
        {
            child.Operation();
        }
    }
}
```

#### Kluczowe wnioski architektoniczne:

* **Rekurencyjne zagnieżdżanie:** Ponieważ `Composite` sam implementuje `IComponent`, elementem dodanym do listy `children` może być zarówno pojedynczy `Leaf`, jak i inny `Composite` (tworząc wielopoziomowe drzewa obiektów).

### B. Konkretny przykład (z laboratorium C8)

* **Zadanie 1 (Zestaw pytań egzaminacyjnych):**
  * `IComponent` $\rightarrow$ `IQuestion` z metodą `void Ask();`.
  * `Leaf` $\rightarrow$ `OpenEndedQuestion` oraz `ClosedEndedQuestion`.
  * `Composite` $\rightarrow$ `QuestionSample : IQuestion` przechowujący `List<IQuestion>` oraz metody `Add(IQuestion)` i `Ask()`.
* **Zadanie domowe (Liczby zespolone):**
  * `IComponent` $\rightarrow$ `IComplex` z getterami `double Modulus { get; }` i `double Phase { get; }`.
  * `Leaf` $\rightarrow$ `ComplexNumber` obliczający moduł i fazę z części rzeczywistej oraz urojonej.
  * `Composite` $\rightarrow$ `ComplexComposite : IComplex` przechowujący `List<IComplex>`, metody `Add`/`Remove` oraz obliczający moduł i fazę całej sumy poprzez zsumowanie rzutów $|z|\cos\varphi$ oraz $|z|\sin\varphi$ wszystkich składników.

---

## 4. Wzorzec Dekorator (Decorator)

### A. Model ogólny i nazewnictwo

Wzorzec **Dekorator** pozwala **dynamicznie dodawać nowe obowiązki lub rozszerzać zachowanie pojedynczego obiektu** w trakcie działania programu poprzez „owijanie” go w kolejne obiekty nakładki. Stanowi elastyczną alternatywę dla dziedziczenia i zapobiega lawinowemu przyrostowi klas dla każdej kombinacji cech ($N^2$).

#### Uczestnicy wzorca:

1. **`IComponent` (Komponent):** Wspólny interfejs definiujący podstawowe operacje dla obiektu bazowego i dekoratorów.
2. **`ConcreteComponent` (Konkretny komponent):** Bazowy obiekt, do którego dokładamy dodatkowe funkcjonalności.
3. **`BaseDecorator` (Abstrakcyjny dekorator):** Klasa abstrakcyjna implementująca `IComponent` i przechowująca chronioną referencję do **jednego** owijanego obiektu (`protected IComponent wrappedObject`). Deleguje wywołania metod i właściwości do `wrappedObject`.
4. **`ConcreteDecoratorA`, `ConcreteDecoratorB` (Konkretne dekoratory):** Klasy dziedziczące po `BaseDecorator`. Nadpisują (`override`) metodę operacji: najpierw wywołują `base.Operation()` (aby zachować działanie wszystkich wewnętrznych warstw), a następnie dopisują własny kod przed lub po tym wywołaniu.

```csharp
abstract class BaseDecorator : IComponent
{
    protected IComponent wrappedObject;
    public BaseDecorator(IComponent component) { wrappedObject = component; }

    public virtual void Operation()
    {
        wrappedObject.Operation();
    }
}

class ConcreteDecorator : BaseDecorator
{
    public ConcreteDecorator(IComponent component) : base(component) { }

    public override void Operation()
    {
        base.Operation();
        // Dodatkowe zachowanie nakładki
    }
}
```

### B. Konkretny przykład (z laboratorium C8)

* `IComponent` $\rightarrow$ `IWeatherAlert` (`CurrentDate` oraz `Alert()`).
* `ConcreteComponent` $\rightarrow$ `NoAlert`, `RainAlert` (oraz pozostałe podstawowe alerty).
* `BaseDecorator` $\rightarrow$ `Decorator : IWeatherAlert` z polem `protected IWeatherAlert wrappedAlert`, delegacją właściwości `CurrentDate` oraz wirtualną metodą `Alert()`.
* `ConcreteDecorator` $\rightarrow$ `WindDecorator`, `FogDecorator`, `SnowDecorator`, które w metodzie `Alert()` wywołują `base.Alert()`, a następnie dopisują własny komunikat pogodowy.

---

# CZĘŚĆ III: Zestawienie porównawcze (Kompozyt vs Dekorator)

| Kryterium porównawcze | Wzorzec Kompozyt (`Composite`) | Wzorzec Dekorator (`Decorator`) |
| :--- | :--- | :--- |
| **Liczba obiektów wewnątrz** | **Wiele** — przechowuje kolekcję (`List<IComponent>`). | **Jeden** — przechowuje pojedynczą referencję (`protected IComponent`). |
| **Główny cel** | Grupowanie obiektów w strukturę drzewa i jednolite zarządzanie całością oraz pojedynczymi elementami. | Dynamiczne wzbogacanie pojedynczego obiektu o kolejne warstwy zachowań bez tworzenia klas kombinacji. |
| **Modyfikacja działania** | Nie modyfikuje działania dzieci — jedynie rozsyła wywołanie dalej lub agreguje wyniki. | Rozszerza działanie owiniętego obiektu, dodając własną logikę przed lub po wywołaniu `base.Operation()`. |
| **Kolejność wykonania** | Zależy od kolejności dodania elementów do listy (`Add`). | Działa jak stos (od najgłębszej warstwy bazowej na zewnątrz poprzez wywołania `base.Operation()`). |