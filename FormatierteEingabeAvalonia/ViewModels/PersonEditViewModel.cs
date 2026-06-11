using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FormatierteEingabeAvalonia.Models;

namespace FormatierteEingabeAvalonia.ViewModels;

/// <summary>
/// Das ViewModel für den modalen Bearbeitungs-/Erfassungs-Dialog.
///
/// Wichtig: Dieses ViewModel kennt nur EINE Person – passend zur Vorgabe,
/// dass das Bearbeitungsfenster nur Zugriff auf die Daten einer Person hat.
/// </summary>
public partial class PersonEditViewModel : ViewModelBase
{
    // Die zu bearbeitende Person. Ist sie null, wird eine neue Person erstellt.
    private readonly Person? _target;

    /// <summary>Titel des Fensters ("Person erfassen" oder "Person bearbeiten").</summary>
    [ObservableProperty]
    private string _windowTitle = "Person erfassen";

    [ObservableProperty]
    private string? _name;

    [ObservableProperty]
    private string? _firstName;

    // Geschlecht über zwei RadioButtons. Die beiden Felder werden gegenseitig
    // exklusiv gehalten (siehe OnIsMannChanged/OnIsFrauChanged).
    [ObservableProperty]
    private bool _isMann = true;

    [ObservableProperty]
    private bool _isFrau;

    /// <summary>Geburtsdatum (für den CalendarDatePicker, der DateTime? erwartet).</summary>
    [ObservableProperty]
    private DateTime? _birthday = DateTime.Today;

    /// <summary>AHV-Nummer im Format ###.####.####.##</summary>
    [ObservableProperty]
    private string? _ahv;

    /// <summary>Gewählte Region (Kanton).</summary>
    [ObservableProperty]
    private Region _selectedRegion = Region.Zuerich;

    /// <summary>Anzahl Kinder (NumericUpDown arbeitet mit decimal).</summary>
    [ObservableProperty]
    private decimal _kids;

    /// <summary>Fehlermeldung, falls die Eingaben ungültig sind.</summary>
    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>Alle Regionen für die Auswahl in der ComboBox.</summary>
    public Region[] Regions { get; } = (Region[])Enum.GetValues(typeof(Region));

    /// <summary>Die gespeicherte Person (erst nach erfolgreichem "Speichern" gesetzt).</summary>
    public Person? ResultPerson { get; private set; }

    /// <summary>Wird ausgelöst, wenn der Dialog geschlossen werden soll (true = gespeichert).</summary>
    public event Action<bool>? CloseRequested;

    /// <summary>Konstruktor für eine NEUE Person.</summary>
    public PersonEditViewModel()
    {
    }

    /// <summary>Konstruktor zum BEARBEITEN einer bestehenden Person.</summary>
    public PersonEditViewModel(Person person)
    {
        _target = person;
        WindowTitle = "Person bearbeiten";

        Name = person.Name;
        FirstName = person.FirstName;
        IsMann = person.Gender == Gender.Mann;
        IsFrau = person.Gender == Gender.Frau;
        Birthday = person.Birthday == default ? DateTime.Today : person.Birthday;
        Ahv = person.Ahv;
        SelectedRegion = person.Region;
        Kids = (decimal)person.Kids;
    }

    // Geschlecht gegenseitig exklusiv halten
    partial void OnIsMannChanged(bool value)
    {
        if (value) IsFrau = false;
    }

    partial void OnIsFrauChanged(bool value)
    {
        if (value) IsMann = false;
    }

    /// <summary>Speichern: prüfen, in die Person schreiben und den Dialog schliessen.</summary>
    [RelayCommand]
    private void Save()
    {
        if (!Validate())
        {
            return; // Fehlermeldung steht in ErrorMessage, Dialog bleibt offen
        }

        // Eine bestehende Person bearbeiten oder eine neue anlegen
        var person = _target ?? new Person();

        person.Name = Name!.Trim();
        person.FirstName = FirstName!.Trim();
        person.Gender = IsFrau ? Gender.Frau : Gender.Mann;
        person.Birthday = Birthday ?? DateTime.Today;
        person.Ahv = Ahv ?? string.Empty;
        person.Region = SelectedRegion;
        person.Kids = (double)Kids;

        ResultPerson = person;
        CloseRequested?.Invoke(true);
    }

    /// <summary>Abbrechen: Dialog ohne Speichern schliessen.</summary>
    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(false);
    }

    /// <summary>Prüft die Eingaben. Gibt false zurück und setzt ErrorMessage bei Fehlern.</summary>
    private bool Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Bitte einen Namen eingeben.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(FirstName))
        {
            ErrorMessage = "Bitte einen Vornamen eingeben.";
            return false;
        }

        // AHV-Nummer muss aus genau 13 Ziffern bestehen (Format ###.####.####.##)
        var digits = (Ahv ?? string.Empty).Count(char.IsDigit);
        if (digits != 13)
        {
            ErrorMessage = "Die AHV-Nummer muss vollständig sein (13 Ziffern).";
            return false;
        }

        ErrorMessage = null;
        return true;
    }
}
