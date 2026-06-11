# Formatierte Eingabe – Personenverwaltung (Avalonia / C#)

> Desktop-Anwendung zur Erfassung und Verwaltung von Personen-Stammdaten mit **formatierter, validierter Eingabe** – umgesetzt mit [Avalonia UI](https://avaloniaui.net/) im sauberen **MVVM**-Pattern.

![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Avalonia](https://img.shields.io/badge/Avalonia%20UI-11.3-8B44AC)
![MVVM](https://img.shields.io/badge/Pattern-MVVM-success)

---

## 📋 Worum geht es?

Die App verwaltet eine Liste von Personen und legt den Fokus auf **formatierte Eingabefelder** – also Felder, bei denen die Eingabe automatisch in ein vorgegebenes Format gezwungen und vor dem Speichern validiert wird:

- **AHV-Nummer** mit fester Eingabemaske `###.####.####.##`
- **Geburtsdatum** über einen Datums-Picker im Format `dd.MM.yyyy`
- **Kinder-Anzahl** über einen Spinner (NumericUpDown, 0–20)
- **Geschlecht** über sich gegenseitig ausschliessende RadioButtons
- **Region** über eine ComboBox mit allen 26 Schweizer Kantonen

## 🖼️ Screenshots

| Übersicht / Navigation | Person erfassen (leer) |
| :---: | :---: |
| ![Übersicht](docs/img/01-uebersicht.png) | ![Erfassen leer](docs/img/02-erfassen-leer.png) |
| **Formular ausgefüllt** | **Neue Person in der Übersicht** |
| ![Erfassen ausgefüllt](docs/img/03-erfassen-ausgefuellt.png) | ![Neue Person](docs/img/04-neue-person.png) |

## ✨ Funktionen

- **Durchblättern** aller erfassten Personen mit `<` / `>` und Positionsanzeige (`1 / 3`)
- **Neu erfassen** über einen modalen Dialog
- **Bearbeiten** der aktuell angezeigten Person
- **Validierung** vor dem Speichern (Name/Vorname vorhanden, AHV-Nummer vollständig = 13 Ziffern) mit klarer Fehlermeldung
- **Formatierte Eingabe** über Eingabemaske, Datums-Picker und Spinner

## 🏗️ Architektur (MVVM)

Die Anwendung trennt sauber zwischen Daten, Logik und Oberfläche:

```
Models/        Reine Datenklassen (Person, Region, Gender)
ViewModels/    Logik & Zustand (Navigation, Validierung, Commands)
Views/         XAML-Oberfläche (Haupt- und Bearbeitungsfenster)
```

Wichtige Designentscheidungen:

- Das **`MainWindowViewModel`** kennt das *gesamte* Modell (die Personenliste) und steuert Navigation und Anzeige.
- Das **`PersonEditViewModel`** kennt bewusst nur *eine* Person – passend zum modalen Bearbeitungsdialog.
- Daten werden über **Two-Way-DataBinding** an die Oberfläche gebunden; Commands (Speichern, Abbrechen, Vor/Zurück) sind im ViewModel implementiert.
- Für `INotifyPropertyChanged` und Commands kommt das **[CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)** zum Einsatz (`[ObservableProperty]`, `[RelayCommand]`).

## 🧱 Projektstruktur

```
FormatierteEingabeAvalonia/
├── Models/
│   ├── Person.cs          # Stammdaten einer Person
│   ├── Region.cs          # Enum aller 26 Kantone
│   └── Gender.cs          # Enum Mann/Frau
├── ViewModels/
│   ├── MainWindowViewModel.cs   # Navigation + Anzeige der Liste
│   ├── PersonViewModel.cs       # Listen-Modell (ObservableCollection)
│   ├── PersonEditViewModel.cs   # Erfassen/Bearbeiten + Validierung
│   └── ViewModelBase.cs
├── Views/
│   ├── MainWindow.axaml         # Übersicht mit Navigation
│   └── PersonEditWindow.axaml   # Modaler Erfassungs-/Bearbeitungsdialog
├── App.axaml
└── Program.cs
```

## 🚀 Starten

Voraussetzung: [.NET SDK](https://dotnet.microsoft.com/download) (Ziel-Framework: `net10.0`).

```bash
# im Ordner mit der .sln-Datei
dotnet restore
dotnet run --project FormatierteEingabeAvalonia
```

Beim Start sind bereits einige Demo-Personen vorhanden, damit Navigation und Anzeige sofort sichtbar sind.

## 🛠️ Tech-Stack

| Bereich | Technologie |
| --- | --- |
| Sprache | C# |
| UI-Framework | Avalonia UI 11.3 (Fluent Theme) |
| Pattern | MVVM |
| MVVM-Helper | CommunityToolkit.Mvvm |
| Laufzeit | .NET 10 |

## 📄 Dokumentation

Die ausführliche Aufgaben-Dokumentation liegt unter [`docs/Dokumentation_Aufgabe1.docx`](docs/Dokumentation_Aufgabe1.docx).

---

*Erstellt von **Gian Kappeler** als Schulprojekt im Rahmen der Applikationsentwicklung.*
