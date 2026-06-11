using System;
using System.Collections.ObjectModel;
using FormatierteEingabeAvalonia.Models;

namespace FormatierteEingabeAvalonia.ViewModels;

/// <summary>
/// Dieses Listen-Modell verwaltet alle Personen in einer ObservableCollection
/// (entspricht der in der Aufgabe geforderten "ArrayList von Personen").
///
/// Das Hauptfenster greift über das <see cref="MainWindowViewModel"/> auf dieses
/// gesamte Modell zu. Der Bearbeitungs-Dialog dagegen sieht nur eine einzelne Person.
/// </summary>
public partial class PersonViewModel : ViewModelBase
{
    private readonly ObservableCollection<Person> personen = new ObservableCollection<Person>();

    public PersonViewModel()
    {
        // Ein paar Demo-Personen, damit das Hauptfenster und die Navigation
        // sofort etwas anzeigen. (In einer echten App kämen die Daten z.B. aus einer Datei.)
        AddPerson("Müller", "Anna", Gender.Frau, new DateTime(1990, 5, 14), "756.1234.5678.97", Region.Zuerich, 2);
        AddPerson("Rossi", "Marco", Gender.Mann, new DateTime(1985, 11, 3), "756.9876.5432.10", Region.Tessin, 0);
        AddPerson("Bernasconi", "Lara", Gender.Frau, new DateTime(2001, 1, 22), "756.4567.8901.23", Region.StGallen, 1);
    }

    /// <summary>Erstellt eine neue Person aus Einzelwerten und fügt sie der Liste hinzu.</summary>
    public void AddPerson(string name, string firstName, Gender gender, DateTime birthday, string ahv, Region region, double kids)
    {
        Add(new Person(name, firstName, gender, birthday, ahv, region, kids));
    }

    /// <summary>Fügt eine bereits erstellte Person der Liste hinzu (vergibt eine laufende Id).</summary>
    public void Add(Person person)
    {
        person.Id = personen.Count;
        personen.Add(person);
    }

    /// <summary>Entfernt die übergebene Person aus der Liste.</summary>
    public void DeletePerson(Person person)
    {
        personen.Remove(person);
    }

    /// <summary>Gibt die gesamte Personenliste zurück.</summary>
    public ObservableCollection<Person> GetAllPerson()
    {
        return personen;
    }

    /// <summary>Gibt alle Personen zur Kontrolle auf der Konsole aus.</summary>
    public void PrintAllPersons()
    {
        for (int i = 0; i < personen.Count; i++)
        {
            var p = personen[i];
            Console.WriteLine($"Eintrag {i}: {p.ToString()}");
        }
    }
}
