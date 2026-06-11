using System;

namespace FormatierteEingabeAvalonia.Models;

/// <summary>
/// Das Model "Person" speichert die Stammdaten einer einzelnen Person.
///
/// Hinweis zur Erweiterung: In der Vorlage waren die Properties als "private"
/// deklariert. An private Eigenschaften kann die Oberfläche (XAML) jedoch nicht
/// binden. Damit das MVVM-DataBinding funktioniert, sind sie hier "public"
/// und nach C#-Konvention in PascalCase benannt.
/// </summary>
public class Person
{
    /// <summary>Eindeutige laufende Nummer der Person.</summary>
    public int Id { get; set; }

    /// <summary>Nachname.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Vorname.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Geschlecht (Mann oder Frau).</summary>
    public Gender Gender { get; set; }

    /// <summary>Geburtsdatum.</summary>
    public DateTime Birthday { get; set; }

    /// <summary>AHV-Nummer im Format ###.####.####.##</summary>
    public string Ahv { get; set; } = string.Empty;

    /// <summary>Wohnregion (Kanton).</summary>
    public Region Region { get; set; }

    /// <summary>Anzahl Kinder.</summary>
    public double Kids { get; set; }

    /// <summary>Leerer Konstruktor (z.B. für eine neue, noch leere Person).</summary>
    public Person()
    {
    }

    /// <summary>Konstruktor mit allen Stammdaten (ohne Id).</summary>
    public Person(string name, string firstName, Gender gender, DateTime birthday, string ahv, Region region, double kids)
    {
        Name = name;
        FirstName = firstName;
        Gender = gender;
        Birthday = birthday;
        Ahv = ahv;
        Region = region;
        Kids = kids;
    }

    /// <summary>Konstruktor mit allen Stammdaten inklusive Id.</summary>
    public Person(int id, string name, string firstName, Gender gender, DateTime birthday, string ahv, Region region, double kids)
        : this(name, firstName, gender, birthday, ahv, region, kids)
    {
        Id = id;
    }

    public override string ToString()
    {
        return $"({FirstName} {Name} {Gender} {Birthday:dd.MM.yyyy} {Ahv} {Region} {Kids})";
    }
}
