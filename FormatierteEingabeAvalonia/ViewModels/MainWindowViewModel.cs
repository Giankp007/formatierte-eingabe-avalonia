using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FormatierteEingabeAvalonia.Models;

namespace FormatierteEingabeAvalonia.ViewModels;

/// <summary>
/// Das ViewModel des Hauptfensters.
///
/// Es hat Zugriff auf das GESAMTE Modell (die Personenliste über <see cref="Model"/>),
/// merkt sich, welche Person gerade angezeigt wird, und stellt die Befehle für die
/// Navigation (vor/zurück) bereit. Das Öffnen der Fenster (Bearbeiten/Neu) übernimmt
/// das Code-Behind des Fensters, da das Anzeigen von Fenstern eine Aufgabe der View ist.
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    /// <summary>Das gesamte Personen-Modell (die Liste).</summary>
    public PersonViewModel Model { get; } = new PersonViewModel();

    /// <summary>Index der aktuell angezeigten Person in der Liste.</summary>
    private int _index;

    public MainWindowViewModel()
    {
        _index = 0;
        UpdateCurrent();
    }

    /// <summary>Kurzzugriff auf die Personenliste.</summary>
    private ObservableCollection<Person> Persons => Model.GetAllPerson();

    /// <summary>Die aktuell angezeigte Person (oder null, wenn die Liste leer ist).</summary>
    [ObservableProperty]
    private Person? _currentPerson;

    /// <summary>Positionsanzeige wie z.B. "1 / 3".</summary>
    public string Position => Persons.Count == 0 ? "0 / 0" : $"{_index + 1} / {Persons.Count}";

    /// <summary>True, wenn überhaupt eine Person angezeigt wird (für den "bearbeiten"-Button).</summary>
    public bool HasCurrent => CurrentPerson != null;

    // ---- Navigation -------------------------------------------------------

    /// <summary>Zur vorherigen Person blättern.</summary>
    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void Previous()
    {
        _index--;
        UpdateCurrent();
    }

    private bool CanGoPrevious() => _index > 0;

    /// <summary>Zur nächsten Person blättern.</summary>
    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void Next()
    {
        _index++;
        UpdateCurrent();
    }

    private bool CanGoNext() => _index < Persons.Count - 1;

    // ---- Hilfsmethoden für das Code-Behind --------------------------------

    /// <summary>
    /// Fügt eine neue Person hinzu und springt direkt zu ihr.
    /// Wird nach dem Speichern im "Neu"-Dialog aufgerufen.
    /// </summary>
    public void AddPersonAndNavigate(Person person)
    {
        Model.Add(person);
        _index = Persons.Count - 1;
        UpdateCurrent();
    }

    /// <summary>
    /// Aktualisiert die Anzeige der aktuellen Person.
    /// Nach dem Bearbeiten muss die Oberfläche die (in der gleichen Instanz)
    /// geänderten Werte neu einlesen.
    /// </summary>
    public void RefreshCurrent()
    {
        // Person-Referenz bleibt gleich -> wir lösen die Aktualisierung der Bindings aus
        OnPropertyChanged(nameof(CurrentPerson));
    }

    /// <summary>Setzt CurrentPerson, Position und den aktiven Zustand der Buttons neu.</summary>
    private void UpdateCurrent()
    {
        if (_index < 0) _index = 0;
        if (_index > Persons.Count - 1) _index = Persons.Count - 1;

        CurrentPerson = (Persons.Count > 0 && _index >= 0 && _index < Persons.Count)
            ? Persons[_index]
            : null;

        OnPropertyChanged(nameof(Position));
        OnPropertyChanged(nameof(HasCurrent));
        PreviousCommand.NotifyCanExecuteChanged();
        NextCommand.NotifyCanExecuteChanged();
    }
}
