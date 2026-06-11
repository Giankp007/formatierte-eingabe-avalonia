using Avalonia.Controls;
using FormatierteEingabeAvalonia.ViewModels;

namespace FormatierteEingabeAvalonia.Views;

/// <summary>
/// Der modale Dialog zum Erfassen/Bearbeiten einer einzelnen Person.
/// </summary>
public partial class PersonEditWindow : Window
{
    /// <summary>Parameterloser Konstruktor (wird vom XAML-Designer benötigt).</summary>
    public PersonEditWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Konstruktor mit ViewModel. Das Fenster schliesst sich selbst, sobald das
    /// ViewModel das CloseRequested-Ereignis auslöst (Speichern = true, Abbrechen = false).
    /// </summary>
    public PersonEditWindow(PersonEditViewModel viewModel) : this()
    {
        DataContext = viewModel;

        // Schliessen ist Sache der View: das ViewModel meldet nur den Wunsch.
        viewModel.CloseRequested += result => Close(result);
    }
}
