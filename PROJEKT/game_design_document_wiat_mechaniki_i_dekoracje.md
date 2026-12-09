# Game Design Document (GDD): Arctic Nuclear Icebreaker

## 1. Tło Fabularne (Lore) i Klimat
* **Świat gry:** Alternatywna, lekko dystopijna rzeczywistość, w której zamarznięte wody Arktyki stały się najważniejszymi szlakami handlowymi globu.
* **Prywatyzacja Arktyki:** Rządy państw przekazały utrzymanie żeglowności wód polarnych prywatnym operatorom i wielkim korporacjom. Liczy się zysk, terminowość i kontrola nad szlakami, a bezpieczeństwo załóg często schodzi na drugi plan.
* **Ścieżka gracza:** Zaczynasz jako niezależny kapitan i operator reaktora na jednym, wysłużonym lodołamaczu atomowym. Z czasem spłacasz długi, ulepszasz sprzęt, zdobywasz licencje frakcyjne, a docelowo – budujesz własną korporację logistyczną (model progresji inspirowany *Euro Truck Simulator 2*, gdzie możesz zarówno dalej pływać osobiście, jak i zarządzać flotą kapitanów AI).

## 2. Główne Mechaniki Rozgrywki

### A. Zarządzanie Reaktorem Jądrowym (Dyspozytornia)
* **Balans mocy:** Kruszenie grubego lodu wymaga potężnej mocy na śrubach napędowych, co zmusza do podnoszenia mocy cieplnej reaktora.
* **Zagrożenia fizyczne:**
  * *Przegrzanie i wzrost ciśnienia:* Ryzyko uszkodzenia rdzenia lub konieczność awaryjnego wygaszenia (SCRAM), które unieruchamia statek na długie godziny.
  * *Zatrucie ksenonowe:* Gwałtowne zdławienie reaktora po dużym obciążeniu utrudnia jego ponowne rozkręcenie.
  * *Zimny Rozruch i Zamarzanie Rurociągów:* W trakcie arktycznych zamieci zbyt mocne skręcenie mocy reaktora powoduje spadek temperatury w obiegach wtórnych poniżej zera. Zawory i rury zamarzają – aby je odblokować, gracz musi przekierować energię na **grzałki rozruchowe**.
* **Zarządzanie kryzysowe:** Awarie pomp, wycieki w obiegu wtórnym czy fałszywe odczyty uszkodzonych czujników wymagają ręcznego diagnozowania problemu i wysyłania zespołów naprawczych do odpowiednich sekcji.

### B. Dynamiczny *Fog of War* i Pomiary Lodu
* **Niepewność przed każdym rejsem:** Lód w Arktyce dryfuje i spiętrza się, dlatego przed każdym wypłynięciem gracz widzi na mapie jedynie szacunkową grubość pokrywy lodowej (obliczoną z określonym błędem pomiarowym).
* **Redukcja błędu pomiarowego:**
  * Przepłynięcie danego odcinka aktualizuje dane o lodzie – przy kolejnych rejsach na tej samej trasie błąd pomiarowy jest znacznie mniejszy (choć nigdy nie spada do zera z powodu dryfu).
  * Gracz może inwestować w **ulepszenia radaru/sonaru pokładowego** (zwiększające zasięg dokładnego skanu przed dziobem), a na etapie korporacyjnym – wykupywać dostęp do **własnych satelitów zwiadowczych**, które minimalizują niepewność na całej mapie Arktyki.

### C. Rodzaje Kontraktów i Placówki na Mapie
1. **Udrożnienie szlaku (Kruszenie lodu):** Przebicie korytarza o określonej długości i grubości lodu w wyznaczonym terminie.
2. **Eskorta konwoju handlowego:** Prowadzenie tankowca lub kontenerowca za swoją rufą. Wymaga pilnowania prędkości – jeśli lodołamacz popłynie za szybko, tor wodny zdąży zamarznąć i uwięzi eskortowaną jednostkę.
3. **Zasilanie stacji polarnych („Pływająca Elektrownia”):** Odizolowane stacje badawcze i platformy wydobywcze na mapie potrzebują energii. Gracz może podpłynąć, podpiąć kabel zasilający i przez kilka tur generować określoną moc z reaktora w zamian za wysoką stawkę. Stacje te pełnią też rolę drogich baz awaryjnych (możliwość zakupu części zamiennych na trasie).

### D. Frakcje, Reputacja i Wybory Strategiczne
W świecie sprywatyzowanej Arktyki działają 3 główne frakcje. Wykonywanie zleceń dla jednej z nich podnosi reputację u niej, ale jednocześnie **pogarsza relacje z jej konkurentami**, co wymusza na graczu specjalizację i wpływa na kształt rozgrywki:
* **Konsorcjum Naftowe (Północny Szelf):**
  * *Specyfika:* Najwyższe stawki finansowe, bardzo napięte terminy i wysokie kary za opóźnienia.
  * *Unikalne mechaniki/nagrody:* Dostęp do ciężkich kontraktów na eskortę gigantycznych tankowców, ulepszeń wzmocnionego kadłuba oraz licencji na ciężkie lodołamacze atomowe o ogromnej mocy.
* **Liga Transportowa (Globalny Tranzyt):**
  * *Specyfika:* Masowe przewozy kontenerowe między portami, nacisk na niezawodność i długie trasy.
  * *Unikalne mechaniki/nagrody:* Dostęp do kontraktów na utrzymywanie stałych magistrali wodnych, tańsze części zamienne w głównych portach oraz premie do wydajności zatrudnianych kapitanów AI.
* **Instytut Polarny (Badania i Ekologia):**
  * *Specyfika:* Rygorystyczne normy bezpieczeństwa (surowe kary za jakiekolwiek wycieki radiacyjne lub przekroczenia temperatury wody zaburtowej).
  * *Unikalne mechaniki/nagrody:* Kontrakty na zasilanie odizolowanych stacji badawczych, dostęp do najnowocześniejszych **sensorów, sonarów i technologii satelitarnych** (najlepsza redukcja *Fog of War*) oraz wysokowydajnych kaset paliwowych.

### E. Rozwój Firmy i Floty (Etap Korporacyjny)
* **Specjalizacje statków:**
  * *Lekki Lodołamacz Przybrzeżny:* Tani w utrzymaniu, szybki, świetny na cienki lód i krótkie zlecenia, bezradny wobec wieloletnich torosów.
  * *Ciężki Lodołamacz Atomowy:* Potężna moc reaktora, kruszy najgrubszy lód i eskortuje wielkie konwoje, ale drogi w serwisie i paliwie.
  * *Lodołamacz Ratowniczy:* Wyposażony w silne systemy holownicze i grzewcze, zarabia na wyciąganiu innych statków uwięzionych w lodzie.
* **Kapitanowie AI:** Zatrudniani kierowcy/kapitanowie różnią się stylem pracy (ostrożni, ryzykowni, oszczędni), co wpływa na tempo realizacji zleceń i częstotliwość awarii ich statków.

## 3. Warstwa Wizualna i Dekoracje (Interfejs 2D)
* **Stylistyka:** Surowy, przemysłowo-morski klimat (ciemne granaty, stalowe szarości, lodowy błękit przełamany bursztynowymi i czerwonymi kontrolkami pulpitu reaktora).
* **Ekran Mapy Arktyki:**
  * Dekoracyjna mapa topograficzna basenu arktycznego z zaznaczonymi portami, stacjami badawczymi, dryfującymi polami lodowymi (wizualizacja *Fog of War* jako półprzezroczystej mgły/szumu radarowego) oraz liniami wytyczonych szlaków.
  * Animowane ikony lodołamacza gracza, eskortowanego konwoju oraz (w późniejszej fazie gry) poruszających się w tle innych statków floty firmy.
* **Ekran Dyspozytornii Reaktora:**
  * Schematyczny przekrój reaktora i obiegów chłodzenia z animowanym przepływem chłodziwa (zmiana koloru w zależności od temperatury – od lodowego błękitu przy zamarzaniu po intensywną czerwień przy przegrzaniu), fizycznymi suwakami prętów kontrolnych i mrugającymi lampkami alarmowymi.