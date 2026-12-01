# Zadanie 3.1 — minutnik

Minutnik w Avalonii zbudowany tak, żeby siedem zasad z lekcji było spełnionych **naraz**.

## Uruchomienie

```bash
dotnet run --project minutnik/minutnik.csproj
```

Projekt: `minutnik/` (Avalonia 12.1.6, .NET 10). Nie dodano żadnych bibliotek
poza tymi, które zakłada szablon `dotnet new avalonia.app`. Cała logika jest
w `minutnik/MainWindow.axaml.cs`.

## Siedem zasad

| Zasada | Jak jest spełniona |
| --- | --- |
| 25 min pracy, 5 min przerwy, obie wartości do zmiany w oknie | Pola `Praca (min)` i `Przerwa (min)`; wartość jest czytana przy zmianie pola i przed startem |
| Jeden przycisk start/pauza, drugi reset | `StartPauseButton` zmienia napis na `Pauza`, `ResetButton` (`Wyzeruj`) zatrzymuje i wraca do pracy |
| Widoczny licznik skończonych cykli | `CyclesTextBlock` pod czasem |
| Po pracy przerwa startuje sama | Po wyzerowaniu czasu pracy licznik cykli rośnie, faza zmienia się na przerwę, a `DispatcherTimer` dalej tyka |
| Czas jako `mm:ss` | Formatowanie `$"{min:00}:{sec:00}"` |
| Interfejs po polsku, nazwy w kodzie po angielsku | Napisy w XAML po polsku; pola, metody i zmienne po angielsku |
| Bez dodatkowych bibliotek | Bez nowych `PackageReference`; zegar to wbudowany `DispatcherTimer` |

Historia ukończonych cykli (`ListBox`, `List<string>`, wpis z godziną) została
dopisana ręką zgodnie z blokiem „Własną ręką: lista” i ma osobny commit
`wlasna reka: historia cykli`. `Add` dopisuje wpis na koniec listy, a
`ItemsSource = _history.ToArray()` daje oknu świeżą kopię, bo zwykła lista
nie powiadamia interfejsu o zmianie.

## Cztery liczby z lekcji — stan na 2026-12-01

Narzędzie do liczenia tokenów: **SharpToken 2.0.6, encoding `cl100k_base`**
(pomiar wykonany 2026-12-01). Własny tokenizer modelu `opencode/big-pickle`
nie jest publicznie opisany, więc poniższe dwie liczby są mierzalnym
odpowiednikiem dla tego samego tekstu, nie komunikatem serwisu modelu.

| Wielkość | Wynik | Skąd |
| --- | --- | --- |
| Pierwsza wiadomość do agenta **po polsku** | **170 tokenów** (461 znaków) | SharpToken 2.0.6 / `cl100k_base`, 2026-12-01 |
| Ta sama wiadomość **po angielsku** | **106 tokenów** (501 znaków) | SharpToken 2.0.6 / `cl100k_base`, 2026-12-01 |
| Okno kontekstu modelu `opencode/big-pickle` | **200 000 tokenów** (z tego wejście: 160 000) | <https://opencode.ai/inference/v1/models>, sprawdzone 2026-12-01 |
| Maksymalna długość jednej odpowiedzi | **32 000 tokenów** | <https://opencode.ai/inference/v1/models>, sprawdzone 2026-12-01 |

Pierwsza wiadomość po polsku (dokładnie tak, jak została wysłana do agenta):

```text
Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy,
potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do
zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako
mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć
sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych
bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych
klas pośredniczących.
```

Odpowiednik po angielsku użyty do pomiaru:

```text
Build a timer in this Avalonia project. It should count down 25 minutes of work,
then 5 minutes of break, and count completed cycles. Both durations should be
changeable in the window. One start/pause button and a second reset button.
Time visible as mm:ss, the cycle counter visible next to it. After work ends,
the break should start automatically. Interface in Polish, code names in English,
no additional libraries. All logic directly in MainWindow.axaml.cs, without
separate intermediary classes.
```

Polska wiadomość rozpada się na wyraźnie więcej tokenów niż angielska, mimo że
ma mniej znaków — widać tu różnicę w gęstości tokenów dla języka polskiego.

## Próba: `25,5` i `25.5`

Aplikacja czyta długości z kulturą `pl-PL` (`double.TryParse` z
`NumberStyles.Float`), więc przecinek jest separatorem dziesiętnym.

| Wpisanie w pole „Praca (min)” | Co się stało |
| --- | --- |
| `25,5` | Zaakceptowane: 25,5 min = 1530 s, wyświetlacz pokazuje `25:30`, odliczanie startuje |
| `25.5` | Odrzucone: `TryParse` zwraca `false`, pole zostaje tak, jak wpisano, wyświetlacz nadal `25:30`, a pod czasem pojawia się `Błędna wartość — wpisz liczbę, np. 25,5`; Start nie uruchamia odliczania, dopóki wpis nie zostanie poprawiony |

Wynik sprawdzony 2026-12-01 tym samym kodem, który używa okno (`ReadSeconds`
w `MainWindow.axaml.cs`): dla `25,5` → 1530 sekund, dla `25.5` → brak liczby.

## Kolejność commitów

- `szkielet: dotnet new avalonia.app` — nowy projekt w świeżym repozytorium,
- `agent: minutnik - siedem zasad i DispatcherTimer` — jedna prośba do agenta,
  jej diff został przeczytany przed zatwierdzeniem,
- `wlasna reka: historia cykli` — zmiana wpisana ręką,
- `dokumentacja: cztery liczby i proba 25,5 / 25.5` — ten plik.

Blok „Własną ręką: lista” zajął około 10 minut; najtrudniejsze było trafienie
w dokładne miejsce po zwiększeniu licznika i pamiętanie o świeżej kopii listy
w `ItemsSource`.

Formularz dla nauczyciela: <https://docs.google.com/forms/d/e/1FAIpQLSc9Da0ossYyhSCMjnkMCqom2VQ9CYpB2L0Kvymb3yt_UYF6rw/viewform?usp=header>
(wypełnij po umieszczeniu repozytorium na GitHubie).
